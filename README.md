# RavenWorkshop

Hands-on RavenDB workshop material in C#. Instead of one large application, the workshop is a library of short, focused snippets. Each snippet shows one feature of RavenDB or its .NET client and can be run on its own.

## Repository layout

| Folder | What it contains |
| --- | --- |
| [`Northwind/`](Northwind/Northwind) | The main workshop: feature snippets that run against the Northwind sample database. |
| [`NorthwindApi/`](NorthwindApi/NorthwindApi) | A small ASP.NET Core Web API that uses RavenDB in a typical service setup. |
| [`Hotel/`](Hotel/Hotel/Hotel) | A standalone scenario (room reservations and bids) that seeds its own data and queries it through indexes. |

## Snippets

The snippets are in [`Northwind/Northwind/Features`](Northwind/Northwind/Features), one folder per feature. A snippet is usually a `static` method that does one thing and explains the result in comments. The indexes, models and seed data it needs sit next to it in the same folder.

## Running a snippet

1. Install the .NET 9 SDK.
2. Start a RavenDB server at `http://127.0.0.1:8080`.
3. Create a database named `demo` and fill it with the Northwind sample data (Studio: **Tasks > Create Sample Data**).
4. Open [`Northwind/Northwind/Advanced.cs`](Northwind/Northwind/Advanced.cs), uncomment the snippet you want to show in `Main` and run the project:

```powershell
dotnet run --project Northwind/Northwind
```

The connection settings are in [`DocumentStoreHolder.cs`](Northwind/Northwind/DocumentStoreHolder.cs).

## Creating your own workshop

A workshop is a single program file. [`Advanced.cs`](Northwind/Northwind/Advanced.cs) is one: its `Main` lists the snippets of an advanced session in the order they are presented.

To build a workshop for a different audience, write a new program file whose `Main` calls the snippets you want, in the order you want, and use it in place of `Advanced.cs` (a project has one entry point). The snippets stay unchanged, so the same library serves an introduction, a deep dive on indexing or a single-topic session.
