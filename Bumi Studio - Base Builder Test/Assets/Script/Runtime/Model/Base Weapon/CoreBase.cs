using UnityEngine;

namespace SenHayato.Runtime
{
    public class CoreBase : Building
    {
        public override void Death()
        {
            GameManager.Instance.GameOver();
            base.Death();
        }
    }
}
