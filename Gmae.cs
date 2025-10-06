using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public enum GameType
    {
        None,
        Lobby,
        Vilage,
        Filde
    }

    public class Game
    {

        private GameType type = GameType.Lobby;
        private Player player = null;
        private Monster monster = null;
        private Random rand = new Random();



        public void EnterGame()
        {
            switch (type)
            {
                case GameType.Lobby:
                    EnterLobby();
                    break;
                case GameType.Vilage:
                    EnterVilage();
                    break;
                case GameType.Filde:
                    EnterFilde();
                    break;
            }

        }
        public void EnterLobby()
        {

            Console.WriteLine("Text RPG에 오신 것을 환영합니다.");
            Console.WriteLine(" 직업을 선택해주세요");
            Console.WriteLine("1. 전사");
            Console.WriteLine("2. 궁수");
            Console.WriteLine("3. 마법사");
            string input = Console.ReadLine();

            switch (input)
            {

                case "1":
                    player = new Knight();
                    type = GameType.Vilage;
                    break;
                case "2":
                    player =new Archar();
                    type = GameType.Vilage;
                    break;
                case "3":
                    player =new Mage();
                    type = GameType.Vilage;
                    break;
                default:
                    PlayerType None;
                    break;
            }

        }
        public void EnterVilage()
        {
            Console.WriteLine("Text RPG마을에 오신 것을 환영합니다.");
            Console.WriteLine("1. 필드로 이동");
            Console.WriteLine("2. 로비로 이동");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    type = GameType.Filde;
                    break;
                case "2":
                    type = GameType.Lobby;
                    break;
                default:
                    break;
            }

        }
        public void EnterFilde()
        {

            Console.WriteLine("Text RPG필드에 도착했습니다.");
            Console.WriteLine("1. 몬스터와 싸우기");
            Console.WriteLine("2. 도망치기(일정확률)");

            CreateMonster();
            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    FightMonster();
                    break;
                case "2":
                    Escape();
                    break;
                default:
                    break;
            }
        }

        public void CreateMonster()
        {
            int valuable = rand.Next(0, 3);
            switch (valuable)
            {
                case 0:
                    monster = new Slime();
                    Console.WriteLine("슬라임이 등장했습니다..");
                    break;
                case 1:
                    monster = new Orc();
                    Console.WriteLine("오크가 등장했습니다.");
                    break;
                case 2:
                    monster = new Skeleton();
                    Console.WriteLine("스켈레톤이 등장했습니다.");
                    break;
            }
        }



        public void Escape()
        {
            int ake = rand.Next(1, 101);
            if (ake <= 30)
            {
                Console.WriteLine("탈출에 성공했습니다.");
                type = GameType.Vilage;
            }
            else
            {
                Console.WriteLine("탈출해 실패했습니다. 싸움 시작");
                FightMonster();
            }
        }

        public void FightMonster()
        {
            while (true)
            {
                int damage = player.GetAttack();
                monster.OneDamage(damage);
                if (monster.Dead())
                {
                    Console.WriteLine("승리했습니다.");
                    Console.WriteLine($"남은 체력{player.GetHp()}");
                    break;
                }
                damage = monster.GetAttack();
                player.OneDamage(damage);
                if (player.Dead())
                {
                    Console.WriteLine("패배했습니다.");
                    type = GameType.Lobby;
                    break;
                }
            }
        }
    }
}