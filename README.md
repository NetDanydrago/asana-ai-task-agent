# TaskAgent

Demo .NET 11 para comparar:

1. una regla determinista que consulta tareas sin responsable;
2. un agente cuyo modelo de lenguaje vive en Microsoft Foundry y consulta esas tareas para sugerir organización y prioridades.

## Ejecutar

```powershell
dotnet run --project src\TaskAgent.Client\TaskAgent.Client.csproj
```

Abrir `http://localhost:5192`.

## Conectar Asana y Foundry

No pegues PATs o tokens en código, chat o documentación. Configura los secretos mediante User Secrets o variables de entorno en `TaskAgent.Client`.

También puedes completar `src\TaskAgent.Client\.env`; ese archivo está ignorado por Git. Usa estas claves:

```dotenv
Asana__AccessToken=
Asana__WorkspaceId=
Foundry__ProjectEndpoint=
Foundry__Model=
```

Configura `Foundry:ProjectEndpoint` con la URL del proyecto de Foundry (terminada en `/api/projects/<proyecto>`) y `Foundry:Model` con el nombre del deployment. El agente usa los SDK de Foundry y `DefaultAzureCredential`; la identidad debe estar autenticada y tener permisos en el proyecto para usar el modelo.

Para autenticarte localmente con Azure CLI, ejecuta `az login` con una cuenta que tenga acceso al proyecto. Reinicia la aplicación después de cambiar la configuración.

## Compilar

```powershell
dotnet build TaskAgent.slnx
```
