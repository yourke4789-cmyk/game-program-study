using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public enum MonsterType
    {
        None=0,
        Slime=1,
        Orc=2,
        Skeleton =3
    }

    public class Monster
    {
        protected int hp;
        protected int attack;
        protected MonsterType type;

        protected void SetInto(int hp, int attack)
        {
            this.hp = hp;
            this.attack = attack;
        }

        protected Monster(MonsterType type)
        {
            this.type = type;
        }
        public int GetAttack() { return attack; }
        public int GetHP() { return hp; }
        public bool Dead() { return hp <= 0; }
        public void OneDamage(int damage)
        {
            hp -= damage;
            if (hp < 0)
                hp = 0;
        }


    }
    public class Orc : Monster
    {

        public Orc() : base(MonsterType.Orc)
        {
            SetInto(20, 15);
        }
    }

    public class Skeleton : Monster
    {

        public Skeleton() : base(MonsterType.Skeleton)
        {
            SetInto(15, 10);
        }
    }

    public class Slime : Monster
    {
        public Slime() : base(MonsterType.Slime)
        {
            SetInto(10, 3);
        }
    }
}
