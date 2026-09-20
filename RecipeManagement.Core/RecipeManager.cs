using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace RecipeManagement.Core;

/// <summary>
/// Implement this class using the five Part A collections as private fields:
/// Dictionary&lt;int, Recipe&gt;, List&lt;string&gt;, LinkedList&lt;int&gt;,
/// Stack&lt;int&gt; and Queue&lt;string&gt;.
/// </summary>
public sealed class RecipeManager : IRecipeManager
{
    // TODO Part A: add your private collection fields here.

    private Dictionary<int, Recipe> recipe = new Dictionary<int, Recipe>();

    private List<string> ShoppingList = new();

    private LinkedList<int> CookPlan = new();

    private Stack<int> RemovedRecipes = new();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        // TODO Part A: validate recipes and build Dictionary<int, Recipe>.
        if (recipes == null)
        {
            throw new ArgumentNullException(nameof(recipes));
        }

        foreach (var i in recipes)
        {
            this.recipe.Add(i.Id, i);
        }
    }

    public int RecipeCount => recipe.Count;
    public int ShoppingItemCount => ShoppingList.Count;
    public int CookingPlanCount => 0;
    public int PendingInstructionCount => 0;
    public int RemovedRecipeCount => RemovedRecipes.Count;

    public bool AddRecipe(Recipe recipe)
    {
        if (recipe == null)
        {
            throw new ArgumentNullException(nameof(recipe));
        }

        if (this.recipe.ContainsKey(recipe.Id))
        {
            return false;
        }
        else
        {
            this.recipe.Add(recipe.Id, recipe);
            return true;
        }
    }

    public Recipe? FindRecipe(int recipeId)
    {
        if(recipe.TryGetValue(recipeId, out Recipe? foundRecipe))
        {
            return foundRecipe;
        }
        else
        {
            return null;
        }
    }

    public bool RemoveRecipe(int recipeId)
    {
        
        if (this.recipe.ContainsKey(recipeId))
        {
            this.recipe.Remove(recipeId);
            return true;
        }
        else
        {
            return false;
        }
    }

    public int AddIngredientsToShoppingList(int recipeId)
    {
        Recipe? foundRecipe = FindRecipe(recipeId);

        if (foundRecipe == null)
        {
            return 0;
        }
        foreach (var i in foundRecipe.Ingredients)
        {
            ShoppingList.Add(i);
        }
        return foundRecipe.Ingredients.Count;
    }

    public IReadOnlyList<string> GetShoppingList() {
        return ShoppingList.AsReadOnly();
    }

    public void ClearShoppingList() 
    {
        ShoppingList.Clear();
    }

    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!recipe.ContainsKey(recipeId))
        {
            return false;
        }

        if (CookPlan.Contains(recipeId))
        {
            return false;
        }
        
        CookPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        if (this.CookPlan.Contains(recipeId))
        {
            CookPlan.Remove(recipeId);
            RemovedRecipes.Push(recipeId);
            return true;
        }
        return false;
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (RemovedRecipes.Count == 0)
        {
            return false;
        }
        
        if (recipe.ContainsKey(RemovedRecipes.Peek()) && !CookPlan.Contains(RemovedRecipes.Peek()))
        {
            var i = RemovedRecipes.Pop();
            CookPlan.AddLast(i);
            return true;
        }

        return false;
    }

    public int? PeekLastRemovedRecipe()
    {
        if (RemovedRecipes.Count == 0)
        {
            return null;
        }
        return RemovedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan() =>
        throw new NotImplementedException("Part A: implement GetCookingPlan.");

    public bool StartCooking(int recipeId) =>
        throw new NotImplementedException("Part A: implement StartCooking.");

    public string? PeekNextInstruction() =>
        throw new NotImplementedException("Part A: implement PeekNextInstruction.");

    public string? CompleteNextInstruction() =>
        throw new NotImplementedException("Part A: implement CompleteNextInstruction.");

    public IReadOnlyList<Recipe> SearchByTitle(string searchText) =>
        throw new NotImplementedException("Part B: implement SearchByTitle.");

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText) =>
        throw new NotImplementedException("Part B: implement SearchByIngredient.");

    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count) =>
        throw new NotImplementedException("Part B: implement GetHighestProteinRecipes.");

    public bool AddSavedRecipe(int recipeId) =>
        throw new NotImplementedException("Part B: implement AddSavedRecipe.");

    public bool RemoveSavedRecipe(int recipeId) =>
        throw new NotImplementedException("Part B: implement RemoveSavedRecipe.");

    public bool IsRecipeSaved(int recipeId) =>
        throw new NotImplementedException("Part B: implement IsRecipeSaved.");

    public IReadOnlyList<int> GetSavedRecipes() =>
        throw new NotImplementedException("Part B: implement GetSavedRecipes.");
}
