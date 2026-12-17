using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    public class EnemyAttackContext
    {
        public event System.Action AttackFinished;

        public EnemyAttackData Data;

        public float LastAttackTime = -999f;
        public bool IsCanAttack => Time.time >= LastAttackTime + Data.AttackCooldown;

        public EnemyAttackContext(EnemyAttackData data)
        {
            Data = Object.Instantiate(data);
        }
    
        public void AttackFinishedInvoke()
        {
            AttackFinished?.Invoke();
        }

        public void Dispose()
        {
            if (Data != null)
                Object.Destroy(Data);
        }
    }
}
