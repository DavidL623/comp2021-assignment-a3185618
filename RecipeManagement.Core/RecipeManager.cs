using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Pipelines;

namespace RecipeManagement.Core;

/// <summary>
/// Implement this class using the five Part A collections as private fields:
/// Dictionary&lt;int, Recipe&gt;, List&lt;string&gt;, LinkedList&lt;int&gt;,
/// Stack&lt;int&gt; and Queue&lt;string&gt;.
/// </summary>
public sealed class RecipeManager : IRecipeManager
{

    private Dictionary<int, Recipe> recipe = new Dictionary<int, Recipe>();

    private List<string> ShoppingList = new();

    private LinkedList<int> CookPlan = new();

    private Stack<int> RemovedRecipes = new();

    private Queue<string> CookInstructions = new();

    private List<int> Savedrecipe = new();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {

        if (recipes == null)
        {
            throw new ArgumentNullException(nameof(recipes));
        }

        foreach (var recipe1 in recipes)
        {
            if (recipe1.Id <= 0)
            {
            throw new ArgumentException("ID must be positive");
            }

            if (string.IsNullOrWhiteSpace(recipe1.Title))
            {
                throw new ArgumentException("Title cannot be blank");
            }

            if (this.recipe.ContainsKey(recipe1.Id))
            {
                throw new ArgumentException("This ID already exists");
            }

            this.recipe.Add(recipe1.Id, recipe1);
        }

    }

    public int RecipeCount => recipe.Count;
    public int ShoppingItemCount => ShoppingList.Count;
    public int CookingPlanCount => CookPlan.Count;
    public int PendingInstructionCount => CookInstructions.Count;
    public int RemovedRecipeCount => RemovedRecipes.Count;

    public bool AddRecipe(Recipe recipe)
    {
        if (recipe == null)
        {
            throw new ArgumentNullException(nameof(recipe));
        }

        if (recipe.Id <= 0)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(recipe.Title))
        {
            return false;      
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
         if (!recipe.ContainsKey(recipeId))
        {
            return false;
        }

        if (CookPlan.Contains(recipeId))
        {
            return false;
        }

        recipe.Remove(recipeId);
        return true;
        
        
    }

    public int AddIngredientsToShoppingList(int recipeId)
    {
        Recipe? foundRecipe = FindRecipe(recipeId);

        if (foundRecipe == null)
        {
            return 0;
        }
        foreach (var ingredient in foundRecipe.Ingredients)
        {
            ShoppingList.Add(ingredient);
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
            var recipeID = RemovedRecipes.Pop();
            CookPlan.AddLast(recipeID);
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

    public IReadOnlyList<int> GetCookingPlan()
    {
        return new List<int>(CookPlan);
    }

    public bool StartCooking(int recipeId)
    {
        if (!recipe.ContainsKey(recipeId))
        {
            return false;
        }
        if (recipe[recipeId].Instructions.Count == 0)
        {
            return false;
        }

        CookInstructions.Clear();
        foreach (var instruction in recipe[recipeId].Instructions)
        {
            CookInstructions.Enqueue(instruction);
        }
        return true;
    }

    public string? PeekNextInstruction()
    {
        if (CookInstructions.Count == 0)
        {
            return null;
        }

        return CookInstructions.Peek();
    }

    public string? CompleteNextInstruction()
    {
        if (CookInstructions.Count == 0)
        {
            return null;
        }

        return CookInstructions.Dequeue();
    }

    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return recipe.Values.ToList();
        }
       
        var title = recipe.Values.Where(x => x.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
        return title;
        
    }

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText) 
    {
        
        var ingredient = recipe.Values.Where(x => x.Ingredients.Any(i => i.Contains(searchText, StringComparison.OrdinalIgnoreCase))).ToList();
        return ingredient;
        
    }

    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count) 
    {
        if (count <= 0)
        {
            return  new List<Recipe>();
        }

        var proteinRecipe = recipe.Values.Where(x => x.Nutrition != null && x.Nutrition.ProteinG != null)
        .OrderByDescending(i => i.Nutrition.ProteinG).Take(count).ToList();

        return proteinRecipe;

    }

    public bool AddSavedRecipe(int recipeId)
    {
        if (Savedrecipe.Contains(recipeId))
        {
            return false;
        }

        if (!recipe.ContainsKey(recipeId))
        {
            return false;
        }
        
        Savedrecipe.Add(recipeId);
        return true;
    }

    public bool RemoveSavedRecipe(int recipeId)
    {
        if (!Savedrecipe.Contains(recipeId))
        {
            return false;
        }

        Savedrecipe.Remove(recipeId);
        return true;
    }


    public bool IsRecipeSaved(int recipeId)
    {
        if (!Savedrecipe.Contains(recipeId))
        {
            return false;
        }

        return true;

    }

    public IReadOnlyList<int> GetSavedRecipes()
    {
        return Savedrecipe;
    }
}
