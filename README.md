# ClearToClose-499
Clear To Close: a .NET Blazor web app that tracks income, bills and debts and shows your debt-to-income ratio. CSE 499 senior project.

## Features

- **Sign In**: create an account and log in; each person sees only their own data
- **Income**: add, edit and delete income sources and see the monthly total
- **Bills**: add, edit and delete bills with a due day and category, and mark them paid for the month
- **Debts**: add, edit and delete debts with the balance owed and monthly payment
- **Dashboard**: monthly income, bills, debt payments, money left, and DTI with a Ready, Close or Not Yet status
- **What-If**: see your DTI if you paid off a debt or took on a new payment
- **Spending**: bar chart of monthly bills by category
- **Export CSV**: download your bills and debts as a CSV file

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run the app

```bash
git clone https://github.com/SadlerKyne/ClearToClose-499.git
cd ClearToClose-499/ClearToClose
dotnet run
```

Open the URL shown in the terminal (for example `http://localhost:5000`).

The SQLite database (`ClearToClose/Data/cleartoclose.db`) is created on first run and is not committed, so each of us has our own local data.

## Run the tests

```bash
dotnet test
```

The xUnit tests in `ClearToClose.Tests` cover the DTI math, monthly totals, What-If, CSV export, and that each user only sees their own data.

## Working on a task

Every sprint task gets its own small branch off `main`.

1. `git switch main` and `git pull`
2. `git switch -c <area>/<task>`, for example `income/income-page`
3. Commit with a short message such as `feat: add income page` or `fix: income total rounding`
4. Push the branch and open a pull request into `main`
5. Merge it, then delete the branch

## Favorite Quotes

> "PowerPoint makes us stupid." — Gen. James Mattis (Shawn Kyne).
> 
> "The future belongs to those who believe in the beauty of their dreams." - Eleanor Roosevelt (Monica Araceli Kyne)

