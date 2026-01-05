//This is just the base of the game.
//Use WASD to control a ball's movement (over like a 40x40 array). use O to increase speed, P to decrease speed.
//Speed will be how many spots in the array it moves per frame (which will be like 1 per second (Thread.Sleep(1000)).
//Hitting a wall will turn it around (like the player just typed the opposite direction)

using System;

class velocityGame
{
    static int[,] grid = new int[20, 20]; //The 20x20 board
    static int velocity = 0; //How many spaces the player moves per frame
    static bool activeGame = true; //Used in Main() to keep the game running
    static string direction = ""; //Used to keep track of direction

    static void playerMovement()
    {
        int row = 0, col = 0;
        for (int i = 0; i < 20; i++) //Find player location
        {
            for (int j = 0; j < 20; j++)
            {
                if (grid[i, j] == 1)
                {
                    row = i;
                    col = j;
                    Console.WriteLine($"Player located at: {row}, {col}");
                    Console.WriteLine($"Moving {direction} at velocity {velocity}");
                }
            }
        }
        try
        {
        if (direction == "w")
        {
            grid[row, col] = 0;
            grid[row-velocity, col] = 1; //move up
        }
        else if (direction == "a")
        {
            grid[row, col] = 0;
            grid[row,col-velocity] = 1; //move left
        }
        else if (direction == "s")
        {
            grid[row, col] = 0;
            grid[row+velocity, col] = 1; //move down
        }
        else if (direction == "d")
        {
            grid[row, col] = 0;
            grid[row,col+velocity] = 1; //move right
        }
        }
        catch
        {
            //If an error occurs (like going out of bounds), reverse direction
            if (direction == "w")
            {
                direction = "s";
                grid[row,col] = 0;
                grid[-(row - velocity), col] = 1; //bounce down
            }
            else if (direction == "a")
            {
                direction = "d";
                grid[row,col] = 0;
                grid[row, -(col - velocity)] = 1; //bounce right
            }
            else if (direction == "s")
            {
                direction = "w";
                grid[row,col] = 0;
                grid[18 - (row + velocity - 20), col] = 1; //bounce up
            }
            else if (direction == "d")
            {
                direction = "a";
                grid[row,col] = 0;
                grid[row, 18 - (col + velocity - 20)] = 1; //bounce left
            }
        }
    }
    static string playerInput(string error, string instruction = "") //checks player inputs
    {
        string? input = "";
        bool completed = false;
        Console.WriteLine(instruction);
        do
        {
            input = Console.ReadLine();
            if (input == null)
                {
                    input = "";
                }
            input = input.ToLower().Trim();
            if (input == "w" || input == "a" || input == "s" || input == "d" || input == "o" || input == "p" || input == "quit" || input == "reset" || input == "")
            {
                return input;
            }
            else
            {
                Console.WriteLine(error);
            }
        } while (!completed);
        return input;
    }

    static string tileDisplay(int tile) //Used in board display
    {
        if (tile == 0)
        {
            return " ";
        }
        else
        {
            return "X";
        }
    }
    static void boardDisplay() //Displays the board
    {
        Console.WriteLine("------------------------------------------");
        for (int i = 0; i < 20; i++)
        {
            Console.Write("|");
            for (int j = 0; j < 20; j++)
            {
                string tile = tileDisplay(grid[i, j]);
                Console.Write(tile + " ");
            }
            Console.Write("|");
            Console.WriteLine();
        }
        Console.WriteLine("------------------------------------------");
    }
    static void Main()
    {
        grid[10, 10] = 1; //Starting position of player
        boardDisplay();
        do
        {
            string input = playerInput("Invalid input. Please enter a valid command.");

            if (input == "o") //Speed up
            {
                velocity++;
            }
            if (input == "p") //Slow down
            {
                velocity--;
                if (velocity < 0)
                {
                    velocity = 0;
                }
            }
            if (input == "w" || input == "a" || input == "s" || input == "d") //Change direction
            {
                direction = input;
                playerMovement();
            }
            else
            {
                playerMovement();
            }
            if (input == "quit") //Quit
            {
                activeGame = false;
            }
            if (input == "reset")  //Reset
            {
                velocity = 0;
                direction = "";
                grid[10, 10] = 1; //Reset player position to center
            }
            Console.Clear();
            boardDisplay();
        } while (activeGame);
        
    }
}