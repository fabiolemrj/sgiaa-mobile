# SGIAA — Mobile

Aplicativo .NET MAUI 10 do SGIAA — Sistema de Gestão de Instrutores e Agenda Acadêmica.

Este repositório foi extraído do monorepo `fabiolemrj/SGIAA`, que permanece como versão de referência.

## Estrutura

```text
SGIAA.Mobile.sln
src/
  SGIAA.Mobile/
    SGIAA.Mobile.csproj
    Services/ApiConfig.cs
    Resources/
    Views/
    ViewModels/
```

## Requisitos

- .NET SDK 10.0.405 (`global.json`)
- Workloads .NET MAUI:
  - Windows: `dotnet workload install maui-windows`
  - Android: `dotnet workload install maui-android`
  - iOS/MacCatalyst: `dotnet workload install maui-ios maui-maccatalyst` (macOS)

## Build

```powershell
dotnet workload restore src/SGIAA.Mobile/SGIAA.Mobile.csproj
dotnet build SGIAA.Mobile.sln -f net10.0-windows10.0.19041.0
dotnet build src/SGIAA.Mobile/SGIAA.Mobile.csproj -f net10.0-android -c Debug
```

## Configuração da API

A URL base da API é definida em `src/SGIAA.Mobile/Services/ApiConfig.cs`:

- Emulador Android: `http://10.0.2.2:5116/api/v1/`
- Windows/iOS simulado: `http://localhost:5116/api/v1/`

Para produção/homologação, apontar para a URL HTTPS pública da API (`https://sgiaa-api.onrender.com/api/v1/` ou domínio próprio). A definição de distribuição e URL de produção depende da decisão PT-08.

## Docker e deploy

O Mobile é um aplicativo nativo e não é containerizado nem implantado no Render.

## Documentação

A documentação funcional, técnica, contrato da API e manuais permanecem no repositório de referência `fabiolemrj/SGIAA` (`docs/`).
