@echo off
cd /d "%~dp0"
"%WinDir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:Escudo.exe Windows\Janela.cs ProjetoUnity\Assets\Scripts\Travessia.cs ProjetoUnity\Assets\Scripts\Paisagem.cs ProjetoUnity\Assets\Scripts\Melodia.cs
if errorlevel 1 pause
