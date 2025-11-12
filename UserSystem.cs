using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace JNLOS
{
    public class UserSystem
    {
        private const string UserDataPath = "user_data.json";
        public string Username { get; private set; } = "Guest";
        public bool HasPassword { get; private set; } = false;
        private byte[] _passwordHash = Array.Empty<byte>();
        private byte[] _passwordSalt = Array.Empty<byte>();

        public UserSystem()
        {
            LoadUserData();
        }

        /// <summary>
        /// 检查是否存在用户账户
        /// </summary>
        /// <returns>如果存在用户账户返回true，否则返回false</returns>
        public bool HasUsers()
        {
            // 检查用户数据文件是否存在且用户名不是默认的Guest
            if (File.Exists(UserDataPath))
            {
                try
                {
                    string json = File.ReadAllText(UserDataPath);
                    var userData = JsonSerializer.Deserialize<UserData>(json);
                    return userData != null && !string.IsNullOrEmpty(userData.Username) && userData.Username != "Guest";
                }
                catch
                {
                    // 数据损坏，视为无用户
                }
            }
            return false;
        }

        /// <summary>
        /// 获取当前用户名
        /// </summary>
        /// <returns>当前用户名</returns>
        public string GetCurrentUsername()
        {
            return Username;
        }

        // CreateUser方法已在其他位置定义

        /// <summary>
        /// 设置当前用户
        /// </summary>
        /// <param name="username">用户名</param>
        public void SetCurrentUser(string username)
        {
            if (!string.IsNullOrWhiteSpace(username))
            {
                Username = username;
                SaveUserData();
            }
        }
        
        /// <summary>
        /// 创建用户账户
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="passwordHash">密码哈希</param>
        public void CreateUser(string username, string passwordHash)
        {
            // 验证用户名
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("用户名不能为空", nameof(username));

            Username = username;
            HasPassword = !string.IsNullOrEmpty(passwordHash);

            if (HasPassword)
            {
                // 注意：这里直接使用密码哈希，不再计算新的哈希
                // 在实际使用中，我们应该确保密码哈希已经是安全的
                _passwordHash = Convert.FromHexString(passwordHash);
                // 生成一个随机的盐值
                using (var hmac = new HMACSHA512())
                {
                    _passwordSalt = hmac.Key;
                }
            }

            SaveUserData();
        }

        /// <summary>
        /// 注册用户（向后兼容）
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>注册是否成功</returns>
        public bool RegisterUser(string username, string password = "")
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return false;

            Username = username;
            HasPassword = !string.IsNullOrEmpty(password);

            if (HasPassword)
            {
                CreatePasswordHash(password, out _passwordHash, out _passwordSalt);
            }

            SaveUserData();
            return true;
        }

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (HasPassword && !VerifyPasswordHash(oldPassword, _passwordHash, _passwordSalt))
                return false;

            HasPassword = !string.IsNullOrEmpty(newPassword);
            if (HasPassword)
            {
                CreatePasswordHash(newPassword, out _passwordHash, out _passwordSalt);
            }
            else
            {
                _passwordHash = Array.Empty<byte>();
                _passwordSalt = Array.Empty<byte>();
            }

            SaveUserData();
            return true;
        }

        public bool VerifyPassword(string password)
        {
            if (!HasPassword) return true;
            return VerifyPasswordHash(password, _passwordHash, _passwordSalt);
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (string.IsNullOrEmpty(password) || storedHash == null || storedHash.Length == 0 || storedSalt == null || storedSalt.Length == 0)
            {
                return false;
            }

            using (var hmac = new HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i]) return false;
                }
            }
            return true;
        }

        private void SaveUserData()
        {
            var userData = new UserData
            {
                Username = Username,
                HasPassword = HasPassword,
                PasswordHash = _passwordHash,
                PasswordSalt = _passwordSalt
            };

            string json = JsonSerializer.Serialize(userData);
            File.WriteAllText(UserDataPath, json);
        }

        private void LoadUserData()
        {
            if (!File.Exists(UserDataPath))
            {
                // 首次运行，需要注册
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(UserDataPath) && File.Exists(UserDataPath))
                {
                    string json = File.ReadAllText(UserDataPath);
                    var userData = JsonSerializer.Deserialize<UserData>(json);
                    if (userData != null)
                    {
                        Username = userData.Username ?? "Guest";
                        HasPassword = userData.HasPassword;
                        _passwordHash = userData.PasswordHash ?? Array.Empty<byte>();
                        _passwordSalt = userData.PasswordSalt ?? Array.Empty<byte>();
                    }
                }
            }
            catch
            {
                // 数据损坏，重新初始化
            }
        }

        private class UserData
        {
            public string Username { get; set; } = "Guest";
            public bool HasPassword { get; set; } = false;
            public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
            public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
        }
    }
}