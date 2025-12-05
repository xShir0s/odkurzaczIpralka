using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sterownik
{
    internal class Program
    {

        public class Urzadzenie
        {

            public void komunikat(string komunikat)
            {
               Console.WriteLine(komunikat);
            }


        }



        public class Pralka : Urzadzenie
        {
            private int program = 0;

            public int ustawProgram(int number)
            {
                program = number;
                return program;
            }

            public void komunikaty(int number)
            {
                if (number > 0 && number <= 12)
                {
                    komunikat("Program został ustawiony \n Odkurzacz włączono,\n Odkurzacz wyładował się \n Odkurzacz wyłączono ");
                  

                }
                else
                {
                    program = 0;
                    komunikat("Podano nie prawidłowy numer programu \n Odkurzacz włączono,\n Odkurzacz wyładował się \n Odkurzacz wyłączono ");
                    
                }


            }





        }

        public class Odkurzacz : Urzadzenie
        {
            private  bool stan = false;
            public void on()
            {
                if (stan == false)
                {
                    komunikat("Włączono Odkurzacz");
                    stan = true;
                }
            }
            public void off() { if(stan == true)
                {
                    komunikat("Wyłączono Odkurzacz");
                    stan = false;
                }
            
            
            }

        }



        static void Main(string[] args)
        {
            Pralka pralka = new Pralka();
            pralka.komunikat("Podaj numer prania 1..12");
            int number = int.Parse( Console.ReadLine());
            pralka.ustawProgram(number);
            pralka.komunikaty(number);

            Console.WriteLine("\n");

            Odkurzacz odkurzacz = new Odkurzacz();
            odkurzacz.on();
            odkurzacz.on();
            odkurzacz.on();
            odkurzacz.komunikat("Odkurzacz wyładował się");
            odkurzacz.off();



        }
    }
}
