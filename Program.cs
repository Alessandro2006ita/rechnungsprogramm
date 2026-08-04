using System;

namespace HalloWelt
{
    class Program
    {
        static double totalPrice = 0;
        static double totalTaxes = 0;

        static object[,] data = {
           { "tomate",3, 7.95},
           { "Fleisch",4, 7.50},
           { "tost",2, 5.75},
           { "tomate",3, 7.95},
           { "Fleisch",4, 7.50},
           { "tost",2, 5.75}
        };

        static void Main(string[] args)
        {


            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //print the cover Letter on the comand Line
            anschreiben();
            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("Produktname\tMenge\t\tUst.19%\t\tPreis\t\tGesamt");


            for (int i = 0; i < 6; i++)
            {
                printRow(i);
            }


            PrintShippingcosts();


            //print the total price on the command line
            Console.WriteLine("");
            Console.WriteLine("gesamtsumme\t\tUmst.:" + Math.Round(totalTaxes, 2) + "€\t\t" + Math.Round(totalPrice, 2) + "€");


            static void printRow(int rowNumber)
            {
                ShowPrice((string)data[rowNumber, 0], (int)data[rowNumber, 1], (double)data[rowNumber, 2]);
            }




            static void PrintShippingcosts()
            {
                if (totalPrice > 140)

                { Console.WriteLine("Versandtkostent\t\t\t\t\t\t\t" + 0 + "€"); }

                else if (totalPrice > 80)

                {
                    Console.WriteLine("Versandtkostent\t\t\t" + Math.Round(2.95 * 0.19, 2) + "€\t\t\t\t" + 2.95 + "€");
                    totalTaxes = totalTaxes + 2.95 * 0.19;
                    totalPrice = totalPrice + 2.95;
                }

                else
                {
                    Console.WriteLine("Versandtkostent\t\t\t" + Math.Round(5.95 * 0.19, 2) + "€\t\t\t\t" + 5 + "€");
                    totalTaxes = totalTaxes + 5.95 * 0.19;
                    totalPrice = totalPrice + 5.95;
                }
            }

        }

        private static void ShowPrice(string v)
        {
            throw new NotImplementedException();
        }

        static void anschreiben()
        {

            string Name = "Herr Peter ";
            string Datum = "01.09.2021 ";

            Console.WriteLine("Hallo " + Name + @",

    hiermiet übersende ich Ihnen die Rechnug für meine Leistungen am " + Datum + @".
    Vielen dank das Sie unsere Leistungen genutzt haben. 
    Mit freundlichen Grüßen,
    Max Muster");
        }

        static void ShowPrice(string Produktname, int amount, double price)
        {

            double total = amount * price;
            //add the total price to the totalPrice variable
            totalPrice = totalPrice + total;
            double taxes = total * 0.19;
            totalTaxes = totalTaxes + taxes;


            Console.WriteLine(Produktname + "\t\t" + amount + "\t\t" + Math.Round(taxes, 2) + "\t\t" + Math.Round(price, 2) + "€\t\t" + total + " €");
        }
    }
}