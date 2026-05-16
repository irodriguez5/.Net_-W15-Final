using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleRpgEntities.Models.Attributes;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleRpgEntities.Models.Characters.Monsters
{
    //wanted to bring this in from my w9 version - basic attack will be bite & special attack will be fire breath 
    public class Dragon : Monster
    {
        
        public int FireDamage { get; set; } //additional damage bc of special attack 

        public override void Attack(ITargetable target)
        {
            int damage = AggressionLevel * 10;
            target.Health -= damage;
            Console.WriteLine($"{Name} lurches forward and bites {target.Name} taking {damage} damage");
        }

        public void FireBreath(ITargetable target)
        {
            target.Health -= FireDamage;
            Console.WriteLine($"{Name} unleashes a fiery breath on {target.Name} taking {FireDamage} damage");
        }

    }
}