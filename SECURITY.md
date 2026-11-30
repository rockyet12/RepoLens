# Security policy · Política de seguridad

## Reporting · Cómo reportar

Do not open a public issue for a security problem. Email **junior.rivaset12d1@gmail.com**
with a description and, if possible, a minimal reproduction. You will get a reply within a
few days.

No abras un issue público para un problema de seguridad. Escribí a
**junior.rivaset12d1@gmail.com** con una descripción y, si es posible, una reproducción
mínima. Vas a recibir respuesta en pocos días.

## Scope · Alcance

This project talks to the GitHub API and, optionally, to an LLM provider.

- **Never commit tokens.** Use environment variables (`GitHub__Token`, `OpenAi__ApiKey`);
  `.env` files are ignored by git.
- The API only reads public repository metadata. It does not execute code from the analysed
  repositories.
- The AI narrator is fed the audit summary, not repository source code.

Este proyecto habla con la API de GitHub y, opcionalmente, con un proveedor de LLM.

- **Nunca commitees tokens.** Usá variables de entorno (`GitHub__Token`, `OpenAi__ApiKey`);
  los archivos `.env` están ignorados por git.
- La API solo lee metadatos públicos del repositorio. No ejecuta código de los repositorios
  analizados.
- Al narrador de IA se le pasa el resumen de la auditoría, no el código fuente del repositorio.

## Supported versions · Versiones soportadas

Only the latest `main` branch receives fixes. · Solo la última versión de `main` recibe arreglos.
