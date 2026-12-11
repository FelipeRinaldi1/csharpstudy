int arraySize = 8;

int[] petID = new int[arraySize];
string[] specie = new string[arraySize];
int[] age = new int[arraySize];
string[] physicalCondition = new string[arraySize];
string[] petPersonality = new string[arraySize];
string[] petNickname = new string[arraySize];

petID[0] = 1;
specie[0] = "Cat";
age[0] = 6;
physicalCondition[0] = "Bad";
petPersonality[0] = "Calm";
petNickname[0] = "Loom";

while (true)
{
    Console.WriteLine("""
    ###CONTOSO PETS MENU###

    0 - Exit.
    1 - List all Pets.
    2 - Add Pet.
    3 - Ensure animal ages and physical descriptions are complete.
    4 - Ensure animal nicknames and personality descriptions are complete.
    5 - Edit an animal’s age.
    6 - Edit an animal’s personality description.
    7 - Display all cats with a specified characteristic.
    8 - Display all dogs with a specified characteristic.

    """);
    Console.WriteLine("Select a option (0-8)\n");

    int option;

    while (!int.TryParse(Console.ReadLine(), out option))
    {
        Console.WriteLine("Invalid value, insert a number");
        break;
    }

    switch (option)
    {
        case 1:
            Console.Clear();
            Console.WriteLine("All Current Pets:");
            for (int i = 0; i < arraySize; i++)
            {
                if (petID[i] == 0)
                {
                    continue;
                }
                Console.WriteLine($"""
                petID = {petID[i]}
                specie = {specie[i]}
                age = {age[i]}
                physicalCondition = {physicalCondition[i]}
                petPersonality = {petPersonality[i]}
                petNickname = {petNickname[i]}
                """);

                Console.WriteLine();
            }
            Console.WriteLine("Press enter to return to the menu...");
            Console.ReadLine();
            Console.Clear();
            break;
        case 2:
            int newIdPosition = Array.IndexOf(petID, 0);

            if (newIdPosition == -1)
            {
                Console.WriteLine("The shelter is full! Cannot add more pets.");
                break;
            }

            int newId = petID.Max() + 1;
            petID[newIdPosition] = newId;

            Console.Write("Enter species (Dog/Cat): ");
            specie[newIdPosition] = Console.ReadLine() ?? "Unknown";

            Console.Write("Enter age: ");
            int parsedAge;
            while (!int.TryParse(Console.ReadLine(), out parsedAge) || parsedAge < 0)
            {
                Console.Write("Invalid age. Enter a valid number: ");
            }
            age[newIdPosition] = parsedAge;

            Console.Write("Enter physical condition: ");
            physicalCondition[newIdPosition] = Console.ReadLine() ?? "";

            Console.Write("Enter personality description: ");
            petPersonality[newIdPosition] = Console.ReadLine() ?? "";

            Console.Write("Enter nickname: ");
            petNickname[newIdPosition] = Console.ReadLine() ?? "";

            Console.WriteLine($"\nPet '{petNickname[newIdPosition]}' registered successfully with ID {newId}!\n");
            break;

        case 3:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
        case 4:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
        case 5:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
        case 6:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
        case 7:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
        case 8:
            Console.WriteLine("this app feature is coming soon - please check back to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            Console.ReadLine();
            Console.Clear();
            break;
    }
    if (option == 0)
    {
        Console.Clear();
        Console.WriteLine("Exiting...");
        break;
    }
}
