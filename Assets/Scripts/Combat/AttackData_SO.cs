using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "New Attack", menuName = "Attack/Attack Data")]
public class AttackData_SO : ScriptableObject
{
    public float attackRange;//攻击范围

    public float skillRange;//远程攻击范围

    public float coolDown;//冷却时间

    public int minDamge;//最小
    public int maxDamge;

    public float criticalMultiplier;//暴击加成百分比

    public float criticalChance;//暴击率
}
