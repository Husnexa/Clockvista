# Builds Clockvista.scr. Needs only Windows (.NET Framework 4.8 compiler is built in).
# The WebView2 package comes from nuget.org the first time and is checked against a known SHA-256.
$ErrorActionPreference='Stop'; Set-Location $PSScriptRoot; Add-Type -A System.IO.Compression,System.IO.Compression.FileSystem
$ver='1.0.4443.33'; $sha='A570CB0767DB31C525040C4F889AA32CEDBD71FF92D5FC2E0E98B85F9530D44B'; $pkg="$PSScriptRoot\lib\pkg"; $nupkg="$PSScriptRoot\lib\w.nupkg"
if(!(Test-Path "$pkg\lib\net462\Microsoft.Web.WebView2.Core.dll")){
  New-Item -ItemType Directory -Force "$PSScriptRoot\lib" | Out-Null
  if(!(Test-Path $nupkg)){ [Net.ServicePointManager]::SecurityProtocol='Tls12'; Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$ver/microsoft.web.webview2.$ver.nupkg" -OutFile $nupkg -UseBasicParsing }
  if((Get-FileHash $nupkg).Hash -ne $sha){ throw 'WebView2 package: wrong SHA-256' }
  [IO.Compression.ZipFile]::ExtractToDirectory($nupkg,$pkg)
}
Copy-Item ..\namoona.html web\ghari.html -Force; Copy-Item ..\THIRD-PARTY-NOTICES.txt web\ -Force
if(Test-Path web.zip){ Remove-Item web.zip }
$z=[IO.Compression.ZipFile]::Open("$PSScriptRoot\web.zip",'Create'); $root="$PSScriptRoot\web\"
Get-ChildItem web -Recurse -File | ForEach-Object { [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z,$_.FullName,$_.FullName.Substring($root.Length).Replace('\','/'),'Optimal') }; $z.Dispose()
$L='lib\pkg\lib\net462'
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:Clockvista.scr /win32icon:icon.ico /win32manifest:app.manifest "/r:$L\Microsoft.Web.WebView2.Core.dll" "/r:$L\Microsoft.Web.WebView2.WinForms.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Runtime.Serialization.dll "/res:$L\Microsoft.Web.WebView2.Core.dll,Microsoft.Web.WebView2.Core.dll" "/res:$L\Microsoft.Web.WebView2.WinForms.dll,Microsoft.Web.WebView2.WinForms.dll" '/res:lib\pkg\build\native\x64\WebView2Loader.dll,WebView2Loader.dll' /res:web.zip,web.zip Clockvista.cs Meez.cs Naya.cs
if($LASTEXITCODE){ throw 'Build failed' }
"{0:N0} bytes, SHA-256 {1}" -f (Get-Item Clockvista.scr).Length,(Get-FileHash Clockvista.scr).Hash
