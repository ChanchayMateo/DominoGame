
public static class CompatibilityMatrix
{
    private static readonly bool[,] matrix =
    {
        // TOM   CHE   BREAD LET   ONI   MEAT  HAM
        { true,  false, false, false, false, false, false }, // TOMATO
        { false, true,  false, false, false, false, false }, // CHEESE
        { false, false, true,  false, false, false, false }, // BREAD
        { false, false, false, true,  false, false, false }, // LETTUCE
        { false, false, false, false, true,  false, false }, // ONION
        { false, false, false, false, false, true,  false }, // MEAT
        { false, false, false, false, false, false, true  }  // HAM
    };

    public static bool CanConnect(
        FoodIngredient first,
        FoodIngredient second)
    {
        return matrix[(int)first, (int)second];
    }

    public static string GetConceptName(FoodIngredient ingredient)
    {
        switch (ingredient)
        {
            case FoodIngredient.Tomato:
                return "TOMATE";

            case FoodIngredient.Cheese:
                return "QUESO";

            case FoodIngredient.Bread:
                return "PAN";

            case FoodIngredient.Lettuce:
                return "LECHUGA";

            case FoodIngredient.Onion:
                return "CEBOLLA";

            case FoodIngredient.Meat:
                return "CARNE";

            case FoodIngredient.Ham:
                return "JAMÓN";

            default:
                return ingredient.ToString();
        }
    }

    public static string GetConnectionExplanation(
        FoodIngredient first,
        FoodIngredient second)
    {
        if (CanConnect(first, second))
        {
            return $"{GetConceptName(first)} puede conectarse con " +
                   $"{GetConceptName(second)}.";
        }

        return $"{GetConceptName(first)} no es compatible con " +
               $"{GetConceptName(second)}.";
    }
}
