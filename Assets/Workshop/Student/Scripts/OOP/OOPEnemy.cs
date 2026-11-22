using TMPro;
using UnityEngine;

namespace Solution
{
    public class OOPEnemy : Character
    {
        public TMP_Text txtHp;
        [Header("Potion Theft")]
        [SerializeField] private bool hasStolenPotion = false;

        private bool TryStealPotion(int x, int y)
        {
            Collider2D[] hits =
                Physics2D.OverlapPointAll(new Vector2(x, y));

            foreach (Collider2D hit in hits)
            {
                if (hit == null) continue;

                HealthPotion blue =
                    hit.GetComponentInParent<HealthPotion>();

                RedPotion red =
                    hit.GetComponentInParent<RedPotion>();

                GreenPotion green =
                    hit.GetComponentInParent<GreenPotion>();

                GameObject potion = null;

                if (blue != null)
                    potion = blue.gameObject;
                else if (red != null)
                    potion = red.gameObject;
                else if (green != null)
                    potion = green.gameObject;

                if (potion != null)
                {
                    Destroy(potion);

                    Debug.Log(name + " ขโมย Potion สำเร็จ!");

                    return true;
                }
            }

            return false;
        }

        public override void SetUP()
        {
            base.SetUP();
            PrintInfo();
            GetRemainEnergy();

            if (txtHp != null)
            {
                txtHp.text = energy.ToString();
            }
        }

        public override bool Hit()
        {
            if (mapGenerator != null && mapGenerator.player != null)
            {
                // ผู้เล่นโจมตีศัตรู
                mapGenerator.player.Attack(this);

                // เช็คว่าถ้าศัตรูยังไม่ตาย ค่อยโจมตีผู้เล่นสวนกลับ
                if (isAlive && energy > 0)
                {
                    Attack(mapGenerator.player);
                }
            }

            return false;
        }

        public void Attack(OOPPlayer _player)
        {
            if (_player != null)
            {
                _player.TakeDamage(AttackPoint);
            }
        }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);

            if (txtHp != null)
            {
                txtHp.text = energy.ToString();
            }
        }

        protected override void CheckDead()
        {
            if (energy <= 0)
            {
                isAlive = false;

                if (mapGenerator != null)
                {
                    if (mapGenerator.mapdata != null &&
                        positionX >= 0 && positionX < mapGenerator.X &&
                        positionY >= 0 && positionY < mapGenerator.Y)
                    {
                        mapGenerator.mapdata[positionX, positionY] = null;
                    }

                    if (mapGenerator.EnemysOnMap != null)
                    {
                        mapGenerator.EnemysOnMap.Remove(this);
                    }
                }

                Destroy(gameObject);
            }
        }

        public void RandomMove()
        {
            if (!isAlive || mapGenerator == null) return;

            int toX = positionX;
            int toY = positionY;

            int random = Random.Range(0, 4);

            switch (random)
            {
                case 0: toY++; break;
                case 1: toY--; break;
                case 2: toX--; break;
                case 3: toX++; break;
            }

            // ตรวจขอบแผนที่
            if (toX < 0 || toX >= mapGenerator.X ||
                toY < 0 || toY >= mapGenerator.Y)
                return;

            // ตรวจสิ่งกีดขวาง
            if (mapGenerator.GetMapData(toX, toY) != null)
                return;

            // แย่ง Potion ได้เพียงครั้งเดียว
            if (!hasStolenPotion)
            {
                if (TryStealPotion(toX, toY))
                {
                    hasStolenPotion = true;
                }
            }

            UpdatePosition(toX, toY);
        }
    }
}