# AzuCakes – Cake Pricing Tool

A web app I'm building for my own cake business, **Azu Cakes**, to calculate the cost of each cake and prepare quotes for customers. It replaces the spreadsheet I used to price my cakes.

**Status:** work in progress.

## Features

**Done**
- Ingredient management: add ingredients with their package size and price, and see the price per gram, ml or unit.
- Recipe costing: each recipe calculates its total cost from its ingredients.

**Coming next**
- Saving data, so nothing is lost when the app closes.
- A recipes page.
- Cake quotes: sale price (cost × 2, adjustable) and a ready-to-send message for customers.

## Tech stack

C# · .NET · Blazor · Bootstrap · Object-oriented programming

## Project structure

| Project | Description |
| --- | --- |
| `AzuCakesBIZ` | Business logic: `Insumo` (ingredient), `Ingrediente` (recipe line) and `Receta` (recipe) classes |
| `AzuCakesWeb` | Blazor web app (user interface) |
| `AzuCakes` | Console app used to test the logic |

## How to run

1. Clone this repository.
2. Open `AzuCakes.slnx` in Visual Studio.
3. Set `AzuCakesWeb` as the startup project and press F5.

---

### En español

Aplicación web que estoy desarrollando para mi emprendimiento de tortas, Azu Cakes. Calcula el costo de cada torta a partir de sus insumos y recetas, y va a armar los presupuestos para los clientes. Hecha con C#, .NET y Blazor.
