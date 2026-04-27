# PolyclinicManager

Простое WPF-приложение на C# для управления базой данных `PolyclinicDB`.

## Что есть в проекте

- вкладка `Пациенты`
- вкладка `Врачи`
- вкладка `Осмотры`
- вкладка `Лекарства`
- вкладка `Назначения`
- кнопка проверки подключения к SQL Server

## Где менять строку подключения

Файл:

- `Services/DatabaseConfig.cs`

По умолчанию используется:

```csharp
Server=(localdb)\MSSQLLocalDB;Database=PolyclinicDB;Integrated Security=true;TrustServerCertificate=true;
```

## Как запустить

1. Откройте `PolyclinicManager.csproj` в Visual Studio 2022.
2. Убедитесь, что база `PolyclinicDB` уже создана в SQL Server.
3. При необходимости поменяйте строку подключения в `DatabaseConfig.cs`.
4. Нажмите `F5`.

## Примечание

Если удаление записи запрещено, это обычно означает, что на нее ссылаются связанные таблицы. Например, нельзя удалить пациента, если у него есть осмотры.
