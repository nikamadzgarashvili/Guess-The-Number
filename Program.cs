using System;

class Program

{
    static void Main(string[] args)
    {
        Random random = new Random();
        int secret = random.Next(1, 111);

        int guess = 0;
        int attempts = 0;
        int maxAttempts = 10;

        List<int> previousGuesses = new List<int>();

        Console.WriteLine("Guess the number between 1-111! 🤔");
        Console.WriteLine("Check if you are smarter than collage graduate! 👨‍🎓 ");
        Console.WriteLine($"you have {maxAttempts} attempts ‼️ NO MORE THAN THAT ‼️");
        Console.WriteLine("(to be honest that should be more than enaugh 😉)");

        while (guess != secret)
        {


            if (attempts == 0)
            {
                Console.WriteLine(" 💪 Write your first guess: ");
            }

            else if (attempts == maxAttempts - 1)
            {
                Console.WriteLine($"I CAN'T BELIEVE, you need more than {attempts} attempts 😬");
                Console.WriteLine("PLease! THINK before you enter next guess (here, if you need it - 🧠");
            }
            else
            {
                Console.WriteLine("try again, but! think CAREFULLY this time: ");
            }



            while (!int.TryParse(Console.ReadLine(), out guess))
            {
                Console.WriteLine("How could you mess up just writing numbers? 😂 try again");
            }



            if (previousGuesses.Contains(guess))
            {
                Console.WriteLine("Ain't no way you can't remember your previous guesses 🥲");
            }

            if (guess < 1 || guess > 111)
            {
                Console.WriteLine("AIN'T NO WAY! 😂 Do you know what 'between' means? 🥹");
                Console.WriteLine("Choose B-E-T-W-E-E-N 1-111, in other words: from 1 to 111. 🤓");
            }


            previousGuesses.Add(guess);
            attempts++;


            if (attempts == 1)
            {
                if (guess < 50 || guess > 60)
                {
                    Console.WriteLine("Really? 🥲 I mean, even 12 years old knows that you gotta start with the middle 🙂");
                    Console.WriteLine("there's still hope. 👍 anyways...");
                }
                    
                else
                {
                    Console.WriteLine("So you DO know how to play, starting with the middle 🤓");
                    Console.WriteLine("it's good... sometimes we don't need friends to play fun games!");
                    Console.WriteLine("(not like you've got one but...) WE ARE DOING GREAT ALONE! 🥳");                    
                }
            }


            if (guess < secret-50 || guess > secret+50)
            {
                Console.WriteLine("🥶 do you know how freezing antarctica is?");
                Console.WriteLine("Well, now you do! it's cold like your guess! ☃️");

                if (guess < secret-50)
                {
                   Console.WriteLine("GUESS HIGHER! ☃️");
                }
                else
                {
                    Console.WriteLine("GUESS LOWER! ☃️");
                }
            }

            else if (guess < secret-25 || guess > secret+25)
            {
                Console.WriteLine("idk what to say, it's a room tempreture 👁️ 👄 👁️");

                if (guess < secret-25)
                {
                   Console.WriteLine("Guess higher! 🤓");
                }

                else
                {
                   Console.WriteLine("Guess lower! 🤓");
                }                
            }

            else if (guess < secret-10 || guess > secret+10)
            {
                Console.WriteLine("oooh we are getting CLOSER, cause it's HOT! 🔥👏");

                if (guess < secret-10)
                {
                    Console.WriteLine("a bit higher! 🧗");
                }

                else 
                {
                    Console.WriteLine("Guess lower! 🤿");
                }                
            }

            else if (guess < secret-5 || guess > secret+5)
            {
                Console.WriteLine("it burning HOT like in SAHARA 🏜️");

                if (guess < secret-5)
                {
                    Console.WriteLine("a little bit higher! 😶‍🌫️");
                }

                else
                {
                    Console.WriteLine("Guess lower! 😶‍🌫️");
                }
            }


            else if (guess < secret-2 || guess > secret+2)
            {
                Console.WriteLine("it burning HOT like sitting next to a fire in SAHARA 🏜️🔥");

                if (guess < secret-2)
                {
                    Console.WriteLine("a teeny tiny bit higher! 🤏");
                }

                else
                {
                    Console.WriteLine("a teeny tiny bit lower! 🤏");
                }

            }

            else if (guess == secret-1 || guess == secret+1)
            {
                Console.WriteLine("you are literally next to an active volacno 👁️ 👄 👁️ 🌋");

                if (guess == secret-1)
                {
                    Console.WriteLine("higher! 🤏");
                }

                else 
                {
                    Console.WriteLine("lower! 🤏");
                }

            }


            if (attempts >= maxAttempts)
            {
                Console.WriteLine("I didn't think it was possible to lose this game... 🤔");
                Console.WriteLine($"Well, here you are! 😂 The Number was {secret}!");
                Console.WriteLine("Try again! You might get this time! 🥹 😂");
                break;
            }
            


        }

        if (guess == secret)
        {
            Console.WriteLine($"WOW! You FINALLY GUESSED IT! 🥳 and it took only {attempts} tries!🤓");
            Console.WriteLine("Good for you! now go get some freinds or let's PLAY AGAIN! 🤓");
        }




    }
}