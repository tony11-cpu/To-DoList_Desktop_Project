# To-DoList Desktop Project

> My first project using ADO.NET and SQL Server — a Windows desktop To-Do List app built with C# and WinForms.

---

## Features

- Add and remove tasks
- Search tasks by keyword
- Filter by **All**, **Pending**, or **Completed**
- Mark tasks as complete

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI | WinForms (.NET Framework) |
| Data Access | ADO.NET |
| Database | SQL Server |
| Language | C# |

---

## Database Setup

1. Open **SSMS**
2. Right-click **Databases** → **Restore Database...**
3. Choose **Device**, click `...`, and select the provided `ToDoListDB` backup file
4. Click **OK** to restore
5. Update the connection string in the project to match your SQL Server instance

---

## How to Run

1. Clone the repo and open the `.sln` in Visual Studio
2. Set up the database (see above)
3. Build and run (`F5`)
