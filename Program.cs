using System.ComponentModel.Design;

namespace dungeons
{
    class Card
    {
        public int pos;
        public int health;
        public int damage;
        public int blood;
        public int type;
        public int tribe;
        public List<int> sigils = new();
        public char[,] face;
        
        public Card(int pos, int type)
        {
            this.pos = pos;
            this.type = type;

            if ( type == 0)
            {
                health = 0;
                damage = 0;
                blood = 0;
                face = new char[,]{
                    { 's', 't', 'o', 'a', 't', '_', '_', '_', '_', '_', blood.ToString()[0] },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },           
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },        
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }
            else if (type == 1)
            {
                health = 4;
                damage = 2;
                blood = 0;
                sigils.Add(1);
                face = new char[,]{
                    { 'w', 'o', 'l', 'f', ' ', ' ', ' ', ' ', ' ', ' ', blood.ToString()[0] },
                    { ' ', '#', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '#', ' ' },
                    { ' ', '#', '#', '#', '#', '#', '#', '#', '#', '#', ' ' },
                    { ' ', ' ', 'O', '#', '#', '#', '#', '#', 'O', ' ', ' ' },
                    { ' ', '#', 'O', '#', '#', '#', '#', '#', 'O', '#', ' ' },
                    { ' ', '#', '#', ' ', '1', ' ', '1', ' ', '#', '#', ' ' },
                    { ' ', '#', '#', ' ', ' ', ' ', ' ', ' ', '#', '#', ' ' },
                    { ' ', ' ', '#', ' ', '1', ' ', '1', ' ', '#', ' ', ' ' },
                    { ' ', ' ', '#', '#', '#', '#', '#', '#', '#', ' ', ' ' },
                    { ' ', '#', '#', '#', '#', '#', '#', '#', '#', '#', ' ' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }
            else if (type == 2)
            {
                health = 3;
                damage = 3;
                blood = 0;
                sigils.Add(1);
                face = new char[,]{
                    { 'd', 'e', 'e', 'r', '1', '1', '1', '1', '1', '1', blood.ToString()[0] },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '#', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }
            else if (type == 3)
            {
                health = 2;
                damage = 4;
                blood = 3;
                sigils.Add(1);
                face = new char[,]{
                    { 'c', 'o', 'w', '1', '1', '1', '1', '1', '1', '1', blood.ToString()[0] },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }
            else if (type == 4)
            {
                health = 1;
                damage = 5;
                blood = 0;
                sigils.Add(1);
                face = new char[,]{
                    { 'l', 'a', 'm', 'b', '1', '1', '1', '1', '1', '1', blood.ToString()[0] },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }
            else
            {
                health = 0;
                damage = 0;
                blood = 0;
                face = new char[,]{
                    { 's', 't', 'o', 'a', '2', '2', '2', '1', '1', '1', blood.ToString()[0] },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { '_', '_', '_', '_', '_', '_', '_', '_', '_', '_', '_' },
                    { damage.ToString()[0], '_', '_', '_', '_', '_', '_', '_', '_', '_', health.ToString()[0] }
                };
            }

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Random rnd = new Random();
            int boardselected = 1;
            int handselected = 1;
            int scale = 0;
            int bloodtemporary = 0;
            int turn = 0;

            List<int> bloodtemporarycards = new();


            List<Card> cardsonplayerside = new();
            List<Card> cardsonenemyside = new();
            List<Card> playerside = new();
            List<Card> enemyside = new();

            List<Card> deck = new();
            deck.Add(new Card(0, 1));
            deck.Add(new Card(0, 2));
            deck.Add(new Card(0, 3));
            deck.Add(new Card(0, 4));
            deck.Add(new Card(0, 1));
            deck.Add(new Card(0, 2));
            deck.Add(new Card(0, 3));
            deck.Add(new Card(0, 4));
            List<Card> hand = new();


            void InitList(List<Card> list)
            {
                for (int i = 0; i < 4; i++)
                {
                    list.Add(new Card(0, 0));
                }
            }
            
            InitList(playerside);
            InitList(enemyside);

            void DrawFromDeck(List<Card> deck, List<Card> hand, int amount)
            {
                for (int i = 0; i < amount; i++)
                {
                    if (deck.Count() > 0)
                    {
                        int cardindex = rnd.Next(0, deck.Count());
                        hand.Add(new Card(deck[cardindex].pos, deck[cardindex].type));
                        deck.RemoveAt(cardindex);
                    }    
                }
            }
            DrawFromDeck(deck, hand, 4);              
            /*
            //sigils
            void RabbitHole(card card)
            {
                hand.Add(new card(0, 4));
            }
            void BeesWithin(card card)
            {

            }
            void Sprinter(card card)
            {

            }
            void TouchOfDeath(card card)
            {

            }
            void fledglig(card card)
            {
                int placedTurn = turn;
                if (turn - placedTurn >= 1)
                {
                    card.health++;
                    card.damage++;
                }
            }
            void DamBuilder(card card)
            {

            }
            //sigils
            */
            //
            int[] scene1 = {0, 0, 0, 5, 1, 1, 1, 1};

            void PlayScene(int[] scene)
            {
                for (int i = 0; i < 4; i++)
                {
                    cardsonenemyside.Add(new Card(i * turn, scene[i]));
                }
            }
            //

            //gameloop
            while (true)
            {
                if (handselected >= hand.Count()) handselected--;
                if (handselected < 0) handselected++;
                if (boardselected >= playerside.Count()) boardselected--;
                if (boardselected < 0) boardselected++;


                for (int i = 0; i < cardsonplayerside.Count(); i++)
                {
                    playerside[cardsonplayerside[i].pos] = cardsonplayerside[i];
                    if (cardsonplayerside[i].health <= 0)
                    {
                        playerside[cardsonplayerside[i].pos] = new Card(0, 0); 
                        cardsonplayerside.RemoveAt(i);
                    }
                }
                for (int i = 0; i < cardsonenemyside.Count; i++)
                {
                    enemyside[cardsonenemyside[i].pos] = cardsonenemyside[i];
                    if (cardsonenemyside[i].health <= 0)
                    {
                        enemyside[cardsonenemyside[i].pos] = new Card(0, 0);
                        cardsonenemyside.RemoveAt(i);
                    }
                }

                if (Console.KeyAvailable)
                {
                    var input = Console.ReadKey(true);

                    //board/hand movement
                    if (input.Key == ConsoleKey.A) boardselected--;
                    if (input.Key == ConsoleKey.D) boardselected++;

                    if (input.Key == ConsoleKey.W) handselected++;
                    if (input.Key == ConsoleKey.S) handselected--;
                    //board/hand movement

                    //passing turn
                    if (input.Key == ConsoleKey.Spacebar)
                    {
                        if (scene1.Count() <= 4 * turn)PlayScene(scene1);

                        for (int i = 0; i < playerside.Count(); i++)
                        {
                            if (enemyside[i].health > 0) enemyside[i].health -= playerside[i].damage;
                            else scale += playerside[i].damage;
                            if (enemyside[i].health < 0) enemyside[i].health = 0;

                            if (playerside[i].health > 0) playerside[i].health -= enemyside[i].damage;
                            else scale -= enemyside[i].damage;
                            if (playerside[i].health < 0) playerside[i].health = 0;


                        }
                        DrawFromDeck(deck, hand, 1);

                        turn++;
                    }
                    //passing turn

                    //places type from hand
                    if (input.Key == ConsoleKey.D1)
                    {
                        if (hand[handselected].blood <= bloodtemporary)
                        {
                            cardsonplayerside.Add(new Card(boardselected, hand[handselected].type));
                            hand.RemoveAt(handselected);
                            for (int i = 0; i < bloodtemporarycards.Count(); i++)
                            {
                                cardsonplayerside.RemoveAt(bloodtemporarycards[i]);
                                playerside.RemoveAt(bloodtemporarycards[i]);
                                //balances playerside out (I CANT CODE)
                                playerside.Add(new Card(0, 0));
                                for (int j = 0; j < playerside.Count(); j++)
                                {
                                    Console.SetCursorPosition(j * 3 + 1, 25);
                                    Console.Write(" ");
                                    Console.SetCursorPosition(j * 3, 25);
                                    Console.Write(" ");
                                    Console.SetCursorPosition(j * 3 + 1, 24);
                                    Console.Write(" ");
                                }
                            }
                            bloodtemporarycards.Clear();
                            for (int i = 0; i < hand.Count() * 4 + 1; i++)
                            {
                                for (int j = 0; j < 2; j++)
                                {
                                    Console.Write(" ");
                                    Console.SetCursorPosition(i, 3 + j);
                                }
                            }
                        }
                        else
                        {
                            int color = rnd.Next(0,11);
                            if (color == 1) Console.ForegroundColor = ConsoleColor.Red;
                            else if (color == 2) Console.ForegroundColor = ConsoleColor.Blue;
                            else if (color == 3) Console.ForegroundColor = ConsoleColor.Yellow;
                            else if (color == 4) Console.ForegroundColor = ConsoleColor.Cyan;
                            else if (color == 5) Console.ForegroundColor = ConsoleColor.DarkBlue;
                            else if (color == 6) Console.ForegroundColor = ConsoleColor.DarkRed;
                            else if (color == 7) Console.ForegroundColor = ConsoleColor.Green;
                            else if (color == 8) Console.ForegroundColor = ConsoleColor.DarkGreen;
                            else if (color == 9) Console.ForegroundColor = ConsoleColor.Magenta;
                            else if (color == 10) Console.ForegroundColor = ConsoleColor.Gray;
                            Console.SetCursorPosition(10,2);
                            Console.Write("Need more blood!");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }
                    //places type from hand

                    //places enemy "wolf" (devtool)
                    if (input.Key == ConsoleKey.D2)
                    {
                        cardsonenemyside.Add(new Card(boardselected, 1));
                    }
                    //places enemy "wolf" (devtool)

                    //draws 4 cards to hand
                    if (input.Key == ConsoleKey.R)
                    {
                        DrawFromDeck(deck, hand, 1);
                        for (int i = 0; i < deck.Count() + 4; i++)
                        {
                            for (int j = 0; j < 2; j++)
                            {
                                Console.Write(" ");
                                Console.SetCursorPosition(i, 6 + j);
                            }
                        }
                    }

                    if (input.Key == ConsoleKey.Z)
                    {
                        bloodtemporary += 1;
                        bloodtemporarycards.Add(playerside[boardselected].pos);
                    }
                }
                Console.SetCursorPosition(1, 1);
                Console.Write(scale);
                Console.SetCursorPosition(1, 2);
                Console.Write(bloodtemporary);

                for (int i = 0; i < playerside.Count(); i ++)
                {
                    if (i == boardselected) Console.ForegroundColor = ConsoleColor.Blue;
                    else Console.ForegroundColor = ConsoleColor.DarkGreen;

                    Console.SetCursorPosition(i * 3 + 1, 25);
                    Console.Write(playerside[i].health);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(i * 3, 25);
                    Console.Write(playerside[i].damage);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(i * 3 + 1, 24);
                    Console.Write(playerside[i].blood);
                    Console.ForegroundColor = ConsoleColor.White;

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.SetCursorPosition(i * 3 + 1, 21);
                    Console.Write(enemyside[i].health);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(i * 3, 21);
                    Console.Write(enemyside[i].damage);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(i * 3 + 1, 20);
                    Console.Write(enemyside[i].blood);
                    Console.ForegroundColor = ConsoleColor.White;

                }

                for (int i = 0; i < hand.Count; i++)
                {
                    if (i == handselected) Console.ForegroundColor = ConsoleColor.Blue;
                    else Console.ForegroundColor = ConsoleColor.DarkGreen;

                    Console.SetCursorPosition(i * 3 + 1, 4);
                    Console.Write(hand[i].health);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(i * 3, 4);
                    Console.Write(hand[i].damage);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(i * 3 + 1, 3);
                    Console.Write(hand[i].blood);
                    Console.ForegroundColor = ConsoleColor.White;
                }


                //if (playerside[0].type != 0423) Console.Write(playerside[0].face[j, i]);
                for(int l = 0; l < 4; l++)
                {
                    if (l == boardselected) Console.ForegroundColor = ConsoleColor.Blue;
                    else Console.ForegroundColor = ConsoleColor.White;
                    for (int i = 0; i < 11; i++)
                    {
                        for (int j = 0; j < 11; j++)
                        {
                            Console.SetCursorPosition(i + 20 + 12 * l, j + 12);
                            if (playerside[l].type != 0) Console.Write(playerside[l].face[j, i]);
                        }
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                    for (int i = 0; i < 11; i++)
                    {
                        for (int j = 0; j < 11; j++)
                        {

                            Console.SetCursorPosition(i + 20 + 12 * l, j);
                            if (enemyside[l].type != 0) Console.Write(enemyside[l].face[j, i]);
                        }
                    }
                }





                //END
                Console.SetCursorPosition(0, 6);
                Console.WriteLine(deck.Count());
                if (scale <= -5)
                {
                    Console.SetCursorPosition(0, 0);
                    Console.WriteLine("You Lost"); break;
                }
                if (scale >= 5)
                {
                    Console.SetCursorPosition(0, 0);
                    Console.WriteLine("you Win!!!"); break;
                }
                //END
            }
            //gameloop
        }
    }
}
