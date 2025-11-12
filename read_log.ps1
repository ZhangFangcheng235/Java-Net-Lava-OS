$src = Join-Path $env:APPDATA 'JNLOS\jnlos.log'
if (Test-Path $src) {
    Copy-Item $src -Destination 'F:\JNLOS\jnlos.log' -Force
    Get-Content 'F:\JNLOS\jnlos.log' -Tail 400
} else {
    Write-Output 'LOG_NOT_FOUND'
}