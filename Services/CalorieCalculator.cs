using NutriTrack.Models;
using NutriTrack.Services.Strategies;
using System;
using System.Collections.Generic;

namespace NutriTrack.Services
{
    public class CalorieCalculator
    {
        private static readonly Dictionary<ActivityLevel, double> ActivityMultipliers =
            new Dictionary<ActivityLevel, double>
            {
                { ActivityLevel.Sedentary, 1.200 },
                { ActivityLevel.Light,     1.375 },
                { ActivityLevel.Moderate,  1.550 },
                { ActivityLevel.Heavy,     1.725 },
                { ActivityLevel.Athlete,   1.500 },
            };

        private const double DefaultMultiplier = 1.2;

        private ICalorieStrategy _strategy;

        public CalorieCalculator()
        {
            _strategy = new MifflinStJeorStrategy();
        }

        public void SetStrategy(ICalorieStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public double CalculateDailyGoal(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            double bmr = _strategy.CalculateBMR(user);

            if (!ActivityMultipliers.TryGetValue(user.Activity, out double multiplier))
                multiplier = DefaultMultiplier;

            return bmr * multiplier;
        }
    }
}
    }
}
