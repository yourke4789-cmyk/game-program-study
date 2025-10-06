using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2;

namespace ConsoleApp2
{
    public enum PlayerType
    {
        None=0,
        Knight=1,
        Archar=2,
        Mage=3
    }

    public  class Player
    {
        protected int hp;
        protected int attack;
        protected PlayerType type;

        protected void SetInto(int hp, int attack)
        {
            this.hp = hp;
            this.attack = attack; 

        }
        protected Player(PlayerType type)
        {
            this.type = type;
        }

        public int GetAttack() { return attack; }
        public int GetHp() { return hp; }
        public bool Dead() { return hp <= 0; }
        public  void OneDamage(int damage)
        {
            hp -= damage;
            if (hp < 0)
                hp = 0;
        }
    }

    public class Knight : Player
    {
        public Knight() : base ( PlayerType.Knight)
        {
            SetInto(100, 10);

        }
            
    }
    public class Archar : Player
    {
        public Archar() : base(PlayerType.Archar)
        {
            SetInto(75, 15);

        }

    }

    public class Mage : Player
    {
        public Mage() : base(PlayerType.Mage)
        {
            SetInto(70, 20);
        }

    }

}
