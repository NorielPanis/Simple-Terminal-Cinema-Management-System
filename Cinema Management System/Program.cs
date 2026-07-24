// Cinema Management System


string[] Movie_Titles = { "Inception", "The Matrix", "Interstellar", "Avatar" }; //These are the movies names.

Console.WriteLine("\n=== TASK 1: MOVIE LINEUP ===");
Console.WriteLine($"Total movies today: {Movie_Titles.GetLength(0)}"); //Showing how many movies are there.
Console.WriteLine($"Featured Movie: {Movie_Titles[2]}"); //Showing the featured movie inside of the array.

//This block of code is for the seating grid of the cinema, consisting of rows and columns, by using the 2D or multi-dimensional array.
int[,] Movie_Seats = {
    { 0, 0, 0, 0, 0,},
    { 0, 0, 0, 0, 0,},
    { 0, 0, 0, 0, 0,}
};


//This is like the pre-booked seats in the cinema
Movie_Seats[0, 2] = 1;
Movie_Seats[1, 4] = 1;
Movie_Seats[2, 0] = 1;

Console.WriteLine("\n=== TASK 2: SEATING CHART ===");
//This is the nested for loop to print the pre-booked seating grid
for (int i = 0; i < Movie_Seats.GetLength(0); i++) //intialization, condition and incrementation of the rows
{
    for (int j = 0; j < Movie_Seats.GetLength(1); j++) //intialization, condition and incrementation of the column.
    {
        if (Movie_Seats[i,j] == 1)
        {
            Console.ForegroundColor = ConsoleColor.Red; //if the row and the column has the value "1", it will make the forecolor to red, indicating that the seat is already occupied
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green; //And for those seats that has the value "0", it make the the forecolor to green, indicating that the seat has not yet been occupied
        }
        Console.Write(Movie_Seats[i,j] + " "); //This code is used to put the array in a grid like position.
    }
    
    Console.WriteLine(); //This is used to add space
}
Console.ResetColor(); //Resets the color so it does not overlap to the next text


//These codes are used if the user wants to book a specific row and column in the seating grid inside the cinema
Console.WriteLine("Enter your desired Row: ");
int RowChoice = Convert.ToInt32(Console.ReadLine()); //Converting the user input to int32 and storing that value to the variable as a row in the grid

Console.WriteLine("Enter your desired Column: ");
int ColChoice = Convert.ToInt32(Console.ReadLine()); //Converting the user input to int32 and storing that value to the variable as a column in the grid

if (Movie_Seats[RowChoice, ColChoice] == 1) //Checking if the user's RowChoice and ColChoice are equal to "1"
{ 
    Console.ForegroundColor = ConsoleColor.Red; //Changes the forecolor's text be red
    Console.WriteLine("Sorry that seat is already occupied!"); //This will print if the seat is already occupied

    //Then I pasted the same for loop a while ago to print the same grid again
    for (int i = 0; i < Movie_Seats.GetLength(0); i++)
    {
        for (int j = 0; j < Movie_Seats.GetLength(1); j++)
        {
            if (Movie_Seats[i, j] == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            Console.Write(Movie_Seats[i, j] + " ");
        }

        Console.WriteLine();
    }
    Console.ResetColor();
}
else //If the seat is not yet occupied
{
    Movie_Seats[RowChoice, ColChoice] = 1; //Then we will change the the value of the user's desired row and column to be "1", indicating that the seat has been occupied by the user
    Console.ForegroundColor = ConsoleColor.Green; //Change the text's forecolor to green
    Console.WriteLine("Succesfully booked!");

    //Then I pasted the same for loop again, but this time the seating grid will be updated due to the user's input
    for (int i = 0; i < Movie_Seats.GetLength(0); i++)
    {
        for (int j = 0; j < Movie_Seats.GetLength(1); j++)
        {
            if (Movie_Seats[i, j] == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            Console.Write(Movie_Seats[i, j] + " ");
        }

        Console.WriteLine();
    }
    Console.ResetColor();
}