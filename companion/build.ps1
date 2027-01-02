$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$f = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /codepage:65001 /target:winexe /out:AmpersandPlay.exe /resource:..\ampersand.png,art.png /r:"$f\WPF\WindowsBase.dll" /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:System.Xaml.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll *.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
$p = Start-Process .\AmpersandPlay.exe -ArgumentList '--test' -Wait -PassThru -WindowStyle Hidden
if ($p.ExitCode) { throw (Get-Content test.log -Raw) }
Get-Content test.log
