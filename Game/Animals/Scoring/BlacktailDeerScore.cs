using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Extensions;
using System.Drawing;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class BlacktailDeerScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float total = Cal(animal);

            total = total - GetTotalAbnormal(animal.GetLeftAntler(), animal.GetScale()) - GetTotalAbnormal(animal.GetRightAntler(), animal.GetScale());

            return Utils.Round(total);
        }

        public static float GetScoreNonTypical(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float total = Cal(animal);
            float total_abnormal = GetTotalAbnormal(animal.GetLeftAntler(), animal.GetScale()) + GetTotalAbnormal(animal.GetRightAntler(), animal.GetScale());

            return Utils.Round(total + total_abnormal);
        }

        private static float Cal(Animal animal) {
            int left_total_points = animal.GetLeftAntler().GetPoints().Count;
            int right_total_points = animal.GetRightAntler().GetPoints().Count;

            float tip_to_tip = Utils.Round(animal.GetTipToTipSpread() / Utils.INCH);
            float greatest_spread = Utils.Round(animal.GetGreatestSpread() / Utils.INCH);
            float inside_spread = Utils.Round(animal.GetInsideSpreadOfMainBeams() / Utils.INCH);

            int total_points = animal.GetAnimalId() is AnimalId.WHITETAIL_DEER_TYPICAL or AnimalId.WHITETAIL_DEER_NON_TYPICAL or AnimalId.ROOSEVELT_ELK ? 8 : 5;

            float[] left_points = new float[total_points];
            float[] right_points = new float[total_points];

            for (int i = 0; i < total_points; i++)
            {
                Animal.Points point_left = animal.GetLeftAntler().GetPoints().Get(i);
                left_points[point_left.GetType()] = Utils.Round((int)Math.Floor(point_left.GetLength() * animal.GetScale()) / Utils.INCH);

                Animal.Points point_right = animal.GetRightAntler().GetPoints().Get(i);
                right_points[point_right.GetType()] = Utils.Round((int)Math.Floor(point_right.GetLength() * animal.GetScale()) / Utils.INCH);
            }

            float left_c1 = Utils.Round((int)Math.Floor(animal.GetLeftAntler().GetCircumferenceH1() * animal.GetScale()) / Utils.INCH);
            float left_c2 = Utils.Round((int)Math.Floor(animal.GetLeftAntler().GetCircumferenceH2() * animal.GetScale()) / Utils.INCH);
            float left_c3 = Utils.Round((int)Math.Floor(animal.GetLeftAntler().GetCircumferenceH3() * animal.GetScale()) / Utils.INCH);
            float left_c4 = Utils.Round((int)Math.Floor(animal.GetLeftAntler().GetCircumferenceH4() * animal.GetScale()) / Utils.INCH);

            float right_c1 = Utils.Round((int)Math.Floor(animal.GetRightAntler().GetCircumferenceH1() * animal.GetScale()) / Utils.INCH);
            float right_c2 = Utils.Round((int)Math.Floor(animal.GetRightAntler().GetCircumferenceH2() * animal.GetScale()) / Utils.INCH);
            float right_c3 = Utils.Round((int)Math.Floor(animal.GetRightAntler().GetCircumferenceH3() * animal.GetScale()) / Utils.INCH);
            float right_c4 = Utils.Round((int)Math.Floor(animal.GetRightAntler().GetCircumferenceH4() * animal.GetScale()) / Utils.INCH);

            inside_spread = Math.Min(inside_spread, Math.Max(left_points[0], right_points[0]));

            float dif_1 = Math.Abs(left_points[0] - right_points[0]);
            float dif_2 = Math.Abs(left_points[1] - right_points[1]);
            float dif_3 = Math.Abs(left_points[2] - right_points[2]);
            float dif_4 = Math.Abs(left_points[3] - right_points[3]);
            float dif_5 = Math.Abs(left_points[4] - right_points[4]);

            float hdif_1 = Math.Abs(left_c1 - right_c1);
            float hdif_2 = Math.Abs(left_c2 - right_c2);
            float hdif_3 = Math.Abs(left_c3 - right_c3);
            float hdif_4 = Math.Abs(left_c4 - right_c4);

            float total = inside_spread + left_points[0] + left_points[1] + left_points[2] + left_points[3] + left_points[4]
                + right_points[0] + right_points[1] + right_points[2] + right_points[3] + right_points[4]
                + left_c1 + left_c2 + left_c3 + left_c4
                + right_c1 + right_c2 + right_c3 + right_c4;

            total = total - (dif_1 + dif_2 + dif_3 + dif_4 + dif_5 + hdif_1 + hdif_2 + hdif_3 + hdif_4);
            return Utils.Round(total);
        }

        private static float GetTotalAbnormal(Animal.Antler antler, float scale) {
            float total = 0;
            foreach (var item in antler.GetAbnomalList()) {
                total = total + (int)Math.Floor(item * scale) / Utils.INCH;
            }

            return Utils.Round(total);
        }
    }
}