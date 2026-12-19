# SGIAA — Mobile

Aplicativo .NET MAUI 10 do SGIAA — Sistema de Gestão de Instrutores e Agenda Acadêmica.

Este repositório foi extraído do monorepo `fabiolemrj/SGIAA`, que permanece como versão de referência.

## Estrutura

```text
SGIAA.Mobile.sln
artifacts/                    # APK assinado para teste (gerado localmente)
src/
  SGIAA.Mobile/
    SGIAA.Mobile.csproj
    Services/ApiConfig.cs
    Resources/
    Views/                    # páginas e telas modais de filtros
    ViewModels/               # MVVM e regras de filtragem local
```

## Funcionalidades

- Login com JWT, restauração de sessão e encerramento pelo menu lateral.
- **Início** com saudação, data atual e atalhos para Agenda, Programações, Instrutores e Turmas.
- **Agenda** com visões Calendário (Mês/Semana/Dia) e Lista, além de filtros por curso, disciplina, instrutor e turma.
- **Programações** com detalhes, encontros, reorganização sujeita a `CALENDARIO_REORGANIZAR_PERIODOS` e filtros por curso, disciplina, instrutor e turma.
- **Instrutores** (somente leitura) com busca por nome, e-mail ou telefone e filtro de situação.
- **Turmas** (somente leitura) com busca por código ou curso e filtros de curso e situação.
- **Sobre** e **Licença AGPL-3.0** acessíveis pelo menu lateral (sem atalho na tela Início).
- Filtros combináveis com resumo visível na lista e ação **Limpar**; a busca textual ignora maiúsculas/minúsculas e acentos.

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

Publicação Android (Release) para teste no aparelho:

```powershell
dotnet publish src/SGIAA.Mobile/SGIAA.Mobile.csproj -f net10.0-android -c Release
```

O APK assinado é gerado em `src/SGIAA.Mobile/bin/Release/net10.0-android/publish/com.sgiaa.mobile-Signed.apk` e a cópia para teste fica em `artifacts/SGIAA-mobile-1.0.0.apk`. Para instalar com o aparelho conectado via depuração USB:

```powershell
adb install -r artifacts/SGIAA-mobile-1.0.0.apk
```

## Configuração da API

A URL base da API é definida em `src/SGIAA.Mobile/Services/ApiConfig.cs` e aponta para a API publicada no Render:

- `https://sgiaa-api.onrender.com/api/v1/`

Para desenvolvimento local contra a API na máquina, use `http://localhost:5116/api/v1/` (Windows/iOS) ou `http://10.0.2.2:5116/api/v1/` (emulador Android).

## Docker e deploy

O Mobile é um aplicativo nativo e não é containerizado nem implantado no Render.

## Documentação

A documentação funcional, técnica, contrato da API e o manual do usuário permanecem no repositório de referência `fabiolemrj/SGIAA` (`docs/`), incluindo `docs/mobile/documentacao-mobile.md` e `docs/manual/mobile/`. O manual publicado é gerado com MkDocs Material e copiado para `public/manual/` do repositório `sgiaa-web`.
