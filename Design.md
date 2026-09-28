# Design

Complete this document for **Part B**.

## 1. Saved recipe collection
Name the C# collection you selected for the saved/favourite feature and explain why it suits add, remove, duplicate prevention and membership checks.

I chose List<int> named Savedrecipe to store my saved recipe ID. I chose it because it's a very familiar collection I have been using
since learning Python. It's a very useful collection that supports adding, removing IDs by literally using Add() and Remove().
Contains method is used to prevent duplication of recipe IDs, and to check if an ID is in already in the list.

## 2. Integration
In a short paragraph, explain how the new Part B features use the existing Part A `RecipeManager` and recipe catalogue.

Part B is an extension of the existing RecipeManager from Part A. Part A features are remaining the same.
The Searching methods, Protein methods, and Adding/Removing methods are using the exsisting recipe catalogue.
A new List: Savedrecipe is created to store the recipe IDs from recipe catalogue.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | List | O(n) | Using Contains() to check if a recipe ID already exists in the list. |
