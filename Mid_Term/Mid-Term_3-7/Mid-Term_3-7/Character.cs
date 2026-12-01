using System;
using System.Collections.Generic;
using System.Text;

namespace Mid_Term_3_7
{
    internal class Character
    {
        private int _id;
        private string _name;
        private int _hp;
        private int _damage;

        public int Id { get { return _id; } }
        public string Name { get { return _name; } } 
        public int Hp { get { return _hp; } }
        public int Damage { get { return _damage; } }
        
        public Character()
        {
            _id = 0;
            _name = "Unknown";
            _hp = 100;
            _damage = 10;
        }

        public Character(int id, string name, int hp, int damage)
        {
            _id = id;
            _name = name;
            _hp = hp;
            _damage= damage;
        }

        public virtual string getInfo()
        {
            return $"ID: {_id} | Name: {_name} | HP: {_hp} | Damage: {_damage}";
        }

        public void takeDamage(int amount)
        {
            if (amount <= 0) return;
            _hp = Math.Max(0, _hp - amount);
        }

        public void attack(Character target)
        {
            target.takeDamage(_damage);
        }

    }
}
