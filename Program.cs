namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = {"épée" , "potion de soin" , "arc à flèches" , "flèches"};
        int[] itemQuantities = {1 , 5 , 1 , 23 };
        int[] itemValues = {40 , 15 , 30 , 3 };
        int totalAmountOfItem = 0;
        int totalInventoryValue = 0;
        int mostExpensiveItemIndex = 0;
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine((i+1) + ". " + itemNames[i] + "  Quantité : " + itemQuantities[i] + "  Valeur unitaire : " + itemValues[i]);
            totalAmountOfItem += itemQuantities[i];
            totalInventoryValue += itemValues[i] * itemQuantities[i];

            if (itemValues[i] > itemValues[mostExpensiveItemIndex])
            {
                mostExpensiveItemIndex = i;
            }
        }
        Console.WriteLine("Nombre total d'éléments dans l'inventaire : " + totalAmountOfItem + ".\nValeur totale de l'inventaire en pièces d'or : " + totalInventoryValue + ".\nItem le plus cher : " + itemNames[mostExpensiveItemIndex] );
    }
}