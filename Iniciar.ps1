Set-Location -LiteralPath $PSScriptRoot
if (!(Test-Path produtos.db) -or !(Get-Item produtos.db).Length) {
    $env:ADMIN_SENHA = [System.Net.NetworkCredential]::new("", (Read-Host "Senha do admin (12 a 128 caracteres)" -AsSecureString)).Password
}
try { dotnet run } finally { Remove-Item Env:ADMIN_SENHA -ErrorAction SilentlyContinue }
