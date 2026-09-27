using System.Collections.Generic;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// Example tests from the assignment specification. Add your own tests as you work.
/// </summary>



public sealed class RecipeManagerTests
{
    [Fact]
    public void TestAddRecipe()
    {
        var manager = CreateManager();

        var recipe = new Recipe
        {
            Id = 30,
            Title = "Recipe C"
        };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Equal(3, manager.RecipeCount);
        Assert.Equal("Recipe C", manager.FindRecipe(30)?.Title);

    }

    [Fact]
    public void TestDuplicateRecipe()
    {
        var manager = CreateManager();

        var recipe = new Recipe
        {
            Id = 10,
            Title = "OneMore Recipe A"
        };

        Assert.False(manager.AddRecipe(recipe));
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);

    }

    [Fact]
    public void TestFindRecipe()
    {
        var manager = CreateManager();

        Assert.Null(manager.FindRecipe(777));
    }

    [Fact]
    public void TestRemoveRecipe()
    {
        var manager = CreateManager();

        var recipe = new Recipe
        {
            Id = 11,
            Title = "Recipe 11"
        };

        Assert.True(manager.AddRecipe(recipe));

        Assert.False(manager.RemoveRecipe(777));
        Assert.True(manager.RemoveRecipe(11));
        Assert.Equal(2, manager.RecipeCount);
        Assert.Null(manager.FindRecipe(11));

        Assert.True(manager.AddRecipeToCookingPlan(10));
        Assert.False(manager.RemoveRecipe(10));
    }

    [Fact]
    public void TestAddIngredientsToShoppingList()
    {
        var manager = CreateManager();

        Assert.Equal(0, manager.AddIngredientsToShoppingList(1234));
        Assert.Equal(1, manager.AddIngredientsToShoppingList(10));
        Assert.Equal(1, manager.ShoppingItemCount);
    }

    [Fact]
    public void TestGetShoppingList()
    {
        var manager = CreateManager();

        Assert.Empty(manager.GetShoppingList());

        manager.AddIngredientsToShoppingList(10);

        Assert.Equal("1 apple", manager.GetShoppingList()[0]);
    }

    [Fact]
    public void TestClearShoppingList()
    {
        var manager = CreateManager();

        manager.AddIngredientsToShoppingList(10);

        Assert.Equal(1, manager.ShoppingItemCount);

        manager.ClearShoppingList();

        Assert.Equal(0, manager.ShoppingItemCount);
    }

    [Fact]
    public void TestAddRecipeToCookingPlan()
    {
        var manager = CreateManager();

        Assert.False(manager.AddRecipeToCookingPlan(30));

        Assert.True(manager.AddRecipeToCookingPlan(20));
        Assert.False(manager.AddRecipeToCookingPlan(20));
        Assert.Equal(1, manager.CookingPlanCount);
    }

    [Fact]
    public void TestRemoveRecipeFromCookingPlan()
    {
        var manager = CreateManager();

        Assert.True(manager.AddRecipeToCookingPlan(20));

        Assert.True(manager.RemoveRecipeFromCookingPlan(20));
        Assert.Equal(1, manager.RemovedRecipeCount);

        Assert.False(manager.RemoveRecipeFromCookingPlan(2000));
    }

    [Fact]
    public void TestRestoreLastRemovedRecipe()
    {
        var manager = CreateManager();

        Assert.False(manager.RestoreLastRemovedRecipe());

        manager.AddRecipeToCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(10);

        Assert.Equal(10, manager.PeekLastRemovedRecipe());

        manager.AddRecipeToCookingPlan(10);
        Assert.False(manager.RestoreLastRemovedRecipe());

        manager.RemoveRecipeFromCookingPlan(10);
        Assert.True(manager.RemoveRecipe(10));

        Assert.False(manager.RestoreLastRemovedRecipe());
    }

    [Fact]
    public void TestPeekLastRemovedRecipe()
    {
        var manager = CreateManager();
        Assert.Null(manager.PeekLastRemovedRecipe());

        manager.AddRecipeToCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(10);

        Assert.Equal(10, manager.PeekLastRemovedRecipe());
    }

    [Fact]
    public void TestGetCookingPlan()
    {
        var manager = CreateManager();

        Assert.Empty(manager.GetCookingPlan());

        manager.AddRecipeToCookingPlan(10);

        var numbers = new int[] { 10 };
        Assert.Equal(numbers, manager.GetCookingPlan());
    }

    [Fact]
    public void TestStartCooking()
    {
        var manager = CreateManager();

        Assert.False(manager.StartCooking(99));
        Assert.False(manager.StartCooking(20));
        Assert.Equal(0, manager.PendingInstructionCount);

        Assert.True(manager.StartCooking(10));
        Assert.Equal(2, manager.PendingInstructionCount);
    }

    [Fact]
    public void TestPeekNextInstruction()
    {
        var manager = CreateManager();

        Assert.Null(manager.PeekNextInstruction());

        Assert.True(manager.StartCooking(10));

        Assert.Equal("First step", manager.PeekNextInstruction());
    }

    [Fact]
    public void TestCompleteNextInstruction()
    {
        var manager = CreateManager();

        Assert.Null(manager.CompleteNextInstruction());

        Assert.True(manager.StartCooking(10));

        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.CompleteNextInstruction());
        Assert.Equal(0, manager.PendingInstructionCount);
    }

    // Part B Testing:
    
    [Fact]
    public void TestSearchByTitle()
    {
        var manager = CreateManager();
        
        var i = manager.SearchByTitle("recipe");

        Assert.Equal(2, i.Count);

        var a = manager.SearchByTitle("A");
        Assert.Contains(a, x => x.Title == "Recipe A");

        var b = manager.SearchByTitle("B");
        Assert.Contains(b, x => x.Title == "Recipe B");
    }

    [Fact]
    public void TestSearchByIngredient()
    {
        var manager = CreateManager();
        
        var i = manager.SearchByIngredient("ApPlE");

        Assert.Single(i);

        Assert.Contains(i, x => x.Title == "Recipe A");
    }

    [Fact]
    public void TestGetHighestProteinRecipes()
    {
        var manager = CreateManager();
        var i = new List<Recipe>();
        Assert.Equal(i, manager.GetHighestProteinRecipes(0));

        var a = new List<Recipe>
        {
            new Recipe { Id = 1, Title = "A", Nutrition = new NutritionInfo { ProteinG = 30 } },
            new Recipe { Id = 2, Title = "B", Nutrition = new NutritionInfo { ProteinG = 20 } }
        };

        var manager1 = new RecipeManager(a);
        var b = manager1.GetHighestProteinRecipes(2);

        Assert.Equal(2, b.Count);
        Assert.Equal("A", b[0].Title);
        Assert.Equal("B", b[1].Title);
    }

    [Fact]
    public void TestAddSavedRecipe()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));

        Assert.False(manager.AddSavedRecipe(10));

        Assert.False(manager.AddSavedRecipe(70));

    }

    [Fact]
    public void TestRemoveSavedRecipe()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));

        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.RemoveSavedRecipe(10));

        Assert.False(manager.RemoveSavedRecipe(20));
        Assert.True(manager.AddSavedRecipe(20));
        Assert.True(manager.RemoveSavedRecipe(20));

    }

    [Fact]
    public void TestIsRecipeSaved()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));

        Assert.True(manager.IsRecipeSaved(10));
        Assert.False(manager.IsRecipeSaved(20));

        Assert.True(manager.AddSavedRecipe(20));
        Assert.True(manager.IsRecipeSaved(20));

    }

    [Fact]
    public void TestGetSavedRecipes()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));

        var result1 = manager.GetSavedRecipes();
        Assert.Contains(10, result1);
    }

    [Fact]
    public void TestPartBWorkflow()
    {
        var manager = CreateManager();

        var i = manager.SearchByTitle("recipe");

        Assert.Equal(2, i.Count);

        manager.GetHighestProteinRecipes(2);

        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.IsRecipeSaved(10));

        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.IsRecipeSaved(10));
    }







    [Fact]
    public void Constructor_BuildsRecipeDictionary()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
    }

    [Fact]
    public void InstructionsAreCompletedInFileOrder()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(10));
        Assert.Equal("First step", manager.PeekNextInstruction());
        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.PeekNextInstruction());
    }

    [Fact]
    public void RemovedRecipesAreRestoredLastInFirstOut()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);
        manager.AddRecipeToCookingPlan(20);
        manager.RemoveRecipeFromCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(20);
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
    }

    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Recipe A",
                Ingredients = new() { "1 apple" },
                Instructions = new() { "First step", "Second step" }
            },
            new Recipe
            {
                Id = 20,
                Title = "Recipe B"
            }
        });
    }
}
