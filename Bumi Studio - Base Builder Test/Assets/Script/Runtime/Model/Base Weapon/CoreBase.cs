using UnityEngine;

namespace SenHayato.Runtime
{
    public class CoreBase : Building
    {
        public override void Death()
        {
            base.Death();
            //Panggil method kalah di game manager
        }
    }
}
