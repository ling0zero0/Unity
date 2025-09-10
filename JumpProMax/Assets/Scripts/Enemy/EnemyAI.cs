using UnityEngine;


using Player.GeneralComponrnt;

namespace Enemy
{
    public class EnemyAI : MonoBehaviour//,IInputProvider
    {
        public bool JumpDown { get; private set; }
        public bool JumpHold { get; private set; }
        //接口
        public Vector2 GetMovementInput()
        {
            return currentDirection;
        }
        
        [SerializeField] private float patrolRange = 5f;//巡逻范围
        [SerializeField] private float chaseRange = 10f;//追逐范围
        [SerializeField] private Transform target; // 通常是玩家
        
        
        private Vector3 initialPosition;//初始位置
        private float directionChangeTimer;//方向改变计时器
        private Vector2 currentDirection;// 当前方向

        private void Start()
        {
            initialPosition = transform.position;
            currentDirection=Random.insideUnitCircle.normalized;//随机生成一个方向
        }
        
        void Update()
        {
            // 简单AI逻辑：巡逻和追逐
            if (target != null && Vector3.Distance(transform.position, target.position) < chaseRange)
            {
                // 追逐目标
                currentDirection = (target.position - transform.position).normalized;
            }
            else
            {
                // 巡逻
                directionChangeTimer += Time.deltaTime;
                if (directionChangeTimer > 3f || 
                    Vector3.Distance(transform.position, initialPosition) > patrolRange)
                {
                    currentDirection = (initialPosition - transform.position).normalized;
                    directionChangeTimer = 0f;
                }
            }
        }
    }
}