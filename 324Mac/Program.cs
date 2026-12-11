// ReSharper disable All
using System;
using System.Collections.Generic;
using System.Linq;

namespace _3ISIP324_Siniavskaya
{
    public enum VragType
    {
        Goblin, // Гоблин — имеет шанс нанести критический урон.
        Skelet, // Скелет — игнорирует защиту игрока.
        Mag, // Маг — имеет шанс наложить «заморозку» (игрок пропускает следующий ход).
        VVG, // ВВГ (раса Гоблин)
        Kovalsky, // Ковальский (раса Скелет)
        ArchimageCpp, // АрхимагC++ (раса Маг)
        PestovC // ПестовС-- (раса Скелет)    
    }
    public enum PredmetType
    {
        Potion, // Зелье
        Weapon, // Оружие
        Armor // Броня
    }

    internal class Program
    {
        // ИЕРАРХИЯ ПРЕДМЕТОВ
        public abstract class Predmet //абстрактный это класс заготовка
        {
            public string Name { get; protected set; } /*protected set позволяет изменять значение внутри самого
                                                       класса и его дочерних классов*/
            public PredmetType Type { get; protected set; }
            public Predmet(string name, PredmetType type)
            {
                Name = name;
                Type = type;
            }
        }
        public class Weapon : Predmet
        {
            public int AttackBonus { get; protected set; }
            public Weapon(string name, int attackBonus)
                : base(name, PredmetType.Weapon)
            {
                AttackBonus = attackBonus;
            }
            public void PrintInfo()
            {
                                                   // ToUpper() переводит название в заглавные буквы
                Console.WriteLine("Название: " + Name.ToUpper() + ", Дополнительная атака: " + AttackBonus);
            }
        }
        public class Armor : Predmet
        {
            public int DefenseBonus { get; protected set; }
            public Armor(string name, int defenseBonus)
                : base(name, PredmetType.Armor)
            {
                DefenseBonus = defenseBonus;
            }
            public void PrintInfo()
            {
                Console.WriteLine("Название: " + Name.ToUpper() + ", Дополнительная защита: " + DefenseBonus); 
            }
        }
        public class Potion : Predmet
        {
            public int HealAmount { get; protected set; }
            public Potion(string name, int healAmount)
                : base(name, PredmetType.Potion)
            {
                HealAmount = healAmount;
            }
            public void PrintInfo()
            {
                Console.WriteLine("Название: " + Name.ToUpper() + ", Восстановление здоровья: " + HealAmount + " HP");
            }
        }
        
        public abstract class Character
        {
            public string Name { get; protected set; }
            public int HP { get; protected set; }
            public int MaxHP { get; protected set; }
            public int Attack { get; protected set; }
            public int Defense { get; protected set; } // защита

            public Character(string name, int hp, int attack, int defense)
            {
                Name = name;
                HP = hp;
                MaxHP = hp;
                Attack = attack;
                Defense = defense;
            }
            public void TakeDamage(int damage) // метод получения урона
            {
                HP = HP - damage;

                if (HP < 0)
                {
                    HP = 0;
                }
            }
        }
        public class Player : Character
        {
            public Weapon UsedWeapon { get; protected set; }
            public Armor UsedArmor { get; protected set; }

            public Player(string name, int hp, int attack, int defense)
                : base(name, hp, attack, defense)
            {
                UsedWeapon = new Weapon("Начальный меч", 0);
                UsedArmor = new Armor("Начальная броня", 0);
            }
            public void ChangeWeapon(Weapon weapon)
            {
                UsedWeapon = weapon;
                Console.WriteLine("Вы экипировали новое оружие!");
                UsedWeapon.PrintInfo();
            }
            public void ChangeArmor(Armor armor)
            {
                UsedArmor = armor;
                Console.WriteLine("Вы экипировали новую броню!");
                UsedArmor.PrintInfo();
            }
            public void UsePotion(Potion potion)
            {
                HP = MaxHP;
                Console.WriteLine("Вы использовали зелье: " + potion.Name);
                Console.WriteLine("Здоровье восстановлено до " + HP + " HP");
            }
        }
        
        public abstract class Vrag : Character
        {
            public VragType Type { get; protected set; }

            public Vrag(string name, int hp, int attack, int defense, VragType type)
                : base(name, hp, attack, defense)
            {
                Type = type;
            }
        }
        public class Goblin : Vrag
        {
            public int CritChance { get; protected set; }

            public Goblin()
                : this("Гоблин", 1, 1, 1, 0) { }

            protected Goblin(string name, double hp, double attack, double defense, int critBonus)
                : base(name, (int)(40 * hp), (int)(10 * attack), (int)Math.Round(3 * defense), VragType.Goblin)
            {
                CritChance = 20 + critBonus;
            }
        }
        public class Skelet : Vrag
        {
            public bool IgnoreDefense { get; protected set; }

            public Skelet()
                : this("Скелет", 1, 1, 1) { }

            protected Skelet(string name, double hp, double attack, double defense)
                : base(name, (int)(50 * hp), (int)(12 * attack), (int)Math.Round(5 * defense), VragType.Skelet)
            {
                IgnoreDefense = true;
            }
        }
        public class Mag : Vrag
        {
            public int FreezeChance { get; protected set; }

            public Mag()
                : this("Маг", 1, 1, 1, 0) { }

            protected Mag(string name, double hp, double attack, double defense, int freezeBonus)
                : base(name, (int)(35 * hp), (int)(15 * attack), (int)Math.Round(2 * defense), VragType.Mag)
            {
                FreezeChance = 20 + freezeBonus;
            }
        }
        
        public class VVG : Goblin
        {
            public VVG()
                : base("ВВГ", 2, 1.5, 1.2, 10) { }
        }
        public class Kovalsky : Skelet
        {
            public Kovalsky()
                : base("Ковальский", 2.5, 1.3, 1.4) { }
        }
        public class ArchimageCpp : Mag
        {
            public ArchimageCpp()
                : base("Архимаг C++", 1.8, 1.6, 1.1, 10) { }
        }
        public class PestovC : Skelet
        {
            public int FreezeChance { get; protected set; }

            public PestovC()
                : base("Пестов С--", 1.3, 1.8, 0.6)
            {
                FreezeChance = 35;
            }
        }
        
        
        static Random random = new Random();
        static Vrag CreateRandomVrag()
        {
            int number = random.Next(1, 4);
            switch (number)
            {
                case 1:
                    return new Goblin();
                case 2:
                    return new Skelet();
                default:
                    return new Mag();
            }
        }
        static Vrag CreateRandomBoss()
        {
            int number = random.Next(1, 5);
            switch (number)
            {
                case 1:
                    return new VVG();
                case 2:
                    return new Kovalsky();
                case 3:
                    return new ArchimageCpp();
                default:
                    return new PestovC();
            }
        }
        
        static int turn = 0;

        static void NextTurn(Player player)
        {
            turn++;

            Console.WriteLine();
            Console.WriteLine("Ход: " + turn);

            if (turn % 10 == 0)
            {
                Vrag boss = CreateRandomBoss();

                Console.WriteLine("ПОЯВИЛСЯ БОСС!");
                Console.WriteLine("Имя: " + boss.Name);
                Console.WriteLine("Здоровье: " + boss.HP);
                Console.WriteLine("Атака: " + boss.Attack);
                Console.WriteLine("Защита: " + boss.Defense);

                Fight(player, boss);
            }
            else
            {
                int eventNumber = random.Next(1, 3);

                if (eventNumber == 1)
                {
                    OpenChest(player);
                }
                else
                {
                    Vrag vrag = CreateRandomVrag();

                    Console.WriteLine("Появился враг!");
                    Console.WriteLine("Имя: " + vrag.Name);
                    Console.WriteLine("Здоровье: " + vrag.HP);
                    Console.WriteLine("Атака: " + vrag.Attack);
                    Console.WriteLine("Защита: " + vrag.Defense);

                    Fight(player, vrag);
                }
            }
        }
        
        static Predmet CreateRandomPredmet()
        {
            int number = random.Next(1, 4);

            switch (number)
            {
                case 1:
                    return new Potion("Большое зелье", 100);

                case 2:
                    return new Weapon("Железный меч", 10);

                default:
                    return new Armor("Железная броня", 10);
            }
        }
        static void OpenChest(Player player)
        {
            Console.WriteLine("Ты нашел сундук!");
            Console.WriteLine("Внутри находится предмет:");

            Predmet predmet = CreateRandomPredmet();

            if (predmet is Potion potion)
            {
                potion.PrintInfo();
                player.UsePotion(potion);
            }
            else if (predmet is Weapon weapon)
            {
                weapon.PrintInfo();

                Console.WriteLine("Твоё текущее оружие:");
                player.UsedWeapon.PrintInfo();

                Console.WriteLine("Экипировать новое оружие?");
                Console.WriteLine("1 — Да");
                Console.WriteLine("0 — Нет");

                string input = Console.ReadLine();

                if (input == "1")
                {
                    player.ChangeWeapon(weapon);
                }
                else
                {
                    Console.WriteLine("Ты выбросил оружие.");
                }
            }
            else if (predmet is Armor armor)
            {
                armor.PrintInfo();

                Console.WriteLine("Твоя текущая броня:");
                player.UsedArmor.PrintInfo();

                Console.WriteLine("Экипировать новую броню?");
                Console.WriteLine("1 — Да");
                Console.WriteLine("0 — Нет");

                string input = Console.ReadLine();

                if (input == "1")
                {
                    player.ChangeArmor(armor);
                }
                else
                {
                    Console.WriteLine("Ты выбросил броню.");
                }
            }
        }
        static void Fight(Player player, Vrag vrag)
        {
            bool playerFrozen = false;
            bool playerDefending = false;

            Console.WriteLine();
            Console.WriteLine("НАЧАЛО БОЯ!");
            Console.WriteLine("Противник: " + vrag.Name);

            while (player.HP > 0 && vrag.HP > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Твоё здоровье: " + player.HP + "/" + player.MaxHP);
                Console.WriteLine("Здоровье врага: " + vrag.HP);
                Console.WriteLine();

                if (playerFrozen == true)
                {
                    Console.WriteLine("Ты заморожен и пропускаешь ход!");
                    playerFrozen = false;
                }
                else
                {
                    Console.WriteLine("Выбери действие:");
                    Console.WriteLine("1 — Атаковать");
                    Console.WriteLine("2 — Защищаться");
                    int choice;
                    while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
                    {
                        Console.WriteLine("Введи 1 или 2:");
                    }

                    if (choice == 1)
                    {
                        int damage = player.Attack + player.UsedWeapon.AttackBonus - vrag.Defense;

                        if (damage < 1) //минимальный урон
                        {
                            damage = 1;
                        }

                        Console.WriteLine("Ты атакуешь врага!");

                        vrag.TakeDamage(damage);

                        Console.WriteLine("Нанесён урон: " + damage);
                    }
                    else
                    {
                        playerDefending = true;
                        Console.WriteLine("Ты приготовился защищаться.");
                    }
                }

                if (vrag.HP <= 0)
                {
                    break;
                }

                int enemyDamage = vrag.Attack;

                if (vrag is Goblin goblin)
                {
                    if (random.Next(1, 101) <= goblin.CritChance)
                    {
                        enemyDamage = enemyDamage * 2;
                        Console.WriteLine("Критический удар!");
                    }
                }
                
                
                if (vrag is Skelet || vrag is PestovC)
                {
                    Console.WriteLine("Враг игнорирует твою защиту!");
                    player.TakeDamage(enemyDamage);
                }
                else if (playerDefending == true)
                {
                    int chance = random.Next(1, 101);

                    if (chance <= 40)
                    {
                        Console.WriteLine("Ты полностью уклонилась от атаки!");
                    }
                    else
                    {
                        int defense = player.Defense + player.UsedArmor.DefenseBonus;
                        int blockPercent = random.Next(70, 101);

                        int blockedDamage = defense * blockPercent / 100;
                        int finalDamage = enemyDamage - blockedDamage;

                        if (finalDamage < 0)
                        {
                            finalDamage = 0;
                        }

                        player.TakeDamage(finalDamage);

                        Console.WriteLine("Ты заблокировала часть урона!");
                        Console.WriteLine("Полученный урон: " + finalDamage);
                    }
                }
                else
                {
                    player.TakeDamage(enemyDamage);
                    Console.WriteLine("Враг нанёс урон: " + enemyDamage);
                }
                
                int freezeChance = 0;
                if (vrag is Mag mag)
                {
                    freezeChance = mag.FreezeChance;
                }
                else if (vrag is PestovC pestov)
                {
                    freezeChance = pestov.FreezeChance;
                }
                if (freezeChance > 0 && random.Next(1, 101) <= freezeChance)
                {
                    playerFrozen = true;
                    Console.WriteLine("Враг заморозил тебя!");
                }

                playerDefending = false;
            }

            if (player.HP <= 0)
            {
                Console.WriteLine("Ты проиграл!");
            }
            else
            {
                Console.WriteLine("Ты победил врага: " + vrag.Name);
            }
        }
        
        static void Main(string[] args)
        {
            Player player = new Player("Игрок", 100, 10, 5);

            Console.WriteLine("Добро пожаловать в игру!");

            while (player.HP > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Нажми Enter для следующего хода или 0 для выхода.");

                string input = Console.ReadLine();

                if (input == "0")
                {
                    break;
                }
                NextTurn(player);
            }

            Console.WriteLine();
            Console.WriteLine("Игра окончена.");

        }
        
        
    }
}

