using GitLab2.Models;
using System;

namespace GitLab2.Models
{
    public class Player
    {
        public BigNumber Gold { get; private set; } = new BigNumber("0");
        public BigNumber Damage { get; private set; } = new BigNumber("1");
        public int UpgradeLevel { get; private set; } = 1;
        public BigNumber UpgradeCost { get; private set; } = new BigNumber("100");

        private const double DamageModifier = 1.2;
        private const double CostModifier = 1.2;

        public bool TryUpgrade()
        {
            if (Gold < UpgradeCost) return false;

            Gold -= UpgradeCost;
            Damage = Damage * DamageModifier;

            UpgradeLevel++;
            UpgradeCost = UpgradeCost * (CostModifier * UpgradeLevel);

            return true;
        }

        public void AddGold(BigNumber amount)
        {
            Gold += amount;
        }
    }
}