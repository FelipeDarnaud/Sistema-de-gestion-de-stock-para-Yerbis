param([string]$Usuario = 'admin')
$ErrorActionPreference = 'Stop'
$bin = Join-Path (Split-Path -Parent $PSScriptRoot) 'bin'
foreach ($dll in 'dominio.dll','negocio.dll','GestionDeStock.dll') {
    Add-Type -Path (Join-Path $bin $dll)
}
$servicio = New-Object negocio.Servicios.Seguridad.UsuarioService
$cuenta = $servicio.ObtenerPorNombreUsuario($Usuario)
if ([GestionDeStock.SeguridadWeb]::RolPermitido($cuenta) -ne 'Admin') {
    throw 'La cuenta debe ser un administrador activo.'
}
if ($cuenta.PasswordHash -ne '!LOGIN_PENDIENTE_SIN_CREDENCIALES!') {
    throw 'Esta cuenta ya tiene una contraseña configurada.'
}
$secreta = Read-Host 'Escribí la contraseña inicial (mínimo 12 caracteres)' -AsSecureString
$confirmacion = Read-Host 'Volvé a escribir la contraseña' -AsSecureString
$puntero = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secreta)
$otro = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($confirmacion)
try {
    $clave = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($puntero)
    if ($clave -cne [Runtime.InteropServices.Marshal]::PtrToStringBSTR($otro)) {
        throw 'Las contraseñas no coinciden.'
    }
    $hash = [GestionDeStock.SeguridadWeb]::GenerarHash($clave)
    $servicio.CambiarPasswordHash($cuenta.IdUsuario, $hash, $cuenta.IdUsuario)
    Write-Host "Contraseña inicial configurada para $Usuario."
} finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($puntero)
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($otro)
    Remove-Variable clave,hash -ErrorAction SilentlyContinue
    $secreta.Dispose()
    $confirmacion.Dispose()
}
