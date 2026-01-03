// See https://aka.ms/new-console-template for more information
using cw2;
using System.Collections.Generic;
using System.ComponentModel;

public class QuizSys
{
    public static List<Admin> admins = new List<Admin>();
    public static List<Student> students = new List<Student>();
    public static List<Quiz> quizzes = new List<Quiz>();
    public static List<Category> categories = new List<Category>();
    public static List<Result> quizresults = new List<Result>();
    public static void Main()
    {
        LoadCategories();
        MainMenu();
    }
    public static void LoadCategories()
    {
        using (var reader = new StreamReader("categories.csv"))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                // Need to convert missing data into 0 for
                // double and int

                if (values[3].Length == 0)
                {
                    values[3] = "0";
                }
                if (values[6].Length == 0)
                {
                    values[6] = "0";
                }
                if (values[7].Length == 0)
                {
                    values[7] = "0";
                }
                if (values[8].Length == 0)
                {
                    values[8] = "0";
                }
                // read each value into the relevant 
                // variable 
                int CategoryID = int.Parse(values[0]);
                string CategoryName = values[2];
                string CategoryDescription = values[1];
              

                Category name = null;

                // Device type is read from the csv file
                switch (CategoryName)
                {
                    case "Programming":
                        name = new Programming(CategoryID, CategoryName);
                        break;
                    case "DataStructures":
                        name = new DataStructures(deviceID, deviceName, cameraResolution);
                        break;
                    case "SmartThermostat":
                        name = new SmartThermostat(deviceID, deviceName, currentTemperature, targetTemperature);
                        break;
                    case "SmartSpeaker":
                        name = new SmartSpeaker(deviceID, deviceName, volume);
                        break;
                }
                // add the device into the list of devices
                if (device != null)
                {
                    devices.Add(device);
                }
            }
        }
    }
    public static void MainMenu()
    {
        while (true)
        {
            Console.WriteLine("Main Menu: ");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Display Quizzes");
            Console.WriteLine("3. Filter quizzes by category");
            Console.WriteLine("4. Exit system");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Quiz.DisplayQuizzes();
                    break;
                case "3":
                    Quiz.FilterByCategory();
                    break;
                case "4":
                    Console.WriteLine("Exiting the system. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}
