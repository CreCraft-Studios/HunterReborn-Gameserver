using CreCraftStudios.HunterReborn.Gameserver.Extensions;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class FallowDeerScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float left_main = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetPoints().Get(0).GetLength() / 10) * animal.GetScale()));
            float right_main = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetPoints().Get(0).GetLength() / 10) * animal.GetScale()));
            float avg_main_points = Utils.Round(((left_main + right_main) / 2) * 0.5f);

            int left_nofBrowPoints = animal.GetLeftAntler().GetNofBrowPoints();
            int right_nofBrowPoints = animal.GetRightAntler().GetNofBrowPoints();

            float left_lgn_tines = 0f;
            float right_lgn_tines = 0f;

            for (int i = 0; i < animal.GetLeftAntler().GetNofBrowPoints(); i++)
            {
                int length = animal.GetLeftAntler().GetPoints().Get((i + 1)).GetLength();
                if (length > left_lgn_tines)
                    left_lgn_tines = length;
            }


            for (int i = 0; i < animal.GetRightAntler().GetNofBrowPoints(); i++)
            {
                int length = animal.GetRightAntler().GetPoints().Get((i + 1)).GetLength();
                if (length > right_lgn_tines)
                    right_lgn_tines = length;
            }

            left_lgn_tines = Utils.Round((int)Math.Floor((left_lgn_tines / 10) * animal.GetScale()));
            right_lgn_tines = Utils.Round((int)Math.Floor((right_lgn_tines / 10) * animal.GetScale()));
            float avg_lgn_tines = Utils.Round(((left_lgn_tines + right_lgn_tines) / 2) * .25f);

            float left_lgn_palms = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetPalmLength() / 10) * animal.GetScale()));
            float right_lgn_palms = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetPalmLength() / 10) * animal.GetScale()));
            float avg_lgn_palms = Utils.Round((left_lgn_palms + right_lgn_palms) / 2);

            float left_wid_palms = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetPalmWidth() / 10) * animal.GetScale()));
            float right_wid_palms = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetPalmWidth() / 10) * animal.GetScale()));
            float avg_wid_palms = Utils.Round(((left_wid_palms + right_wid_palms) / 2) * 1.5f);

            float left_cir_coronets = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH1() / 10) * animal.GetScale()));
            float right_cir_coronets = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH1() / 10) * animal.GetScale()));
            float avg_cir = Utils.Round((left_cir_coronets + right_cir_coronets) / 2);

            float left_cir_lower = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH2() / 10) * animal.GetScale()));
            float right_cir_lower = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH2() / 10) * animal.GetScale()));
            float cir_lower = Utils.Round(left_cir_lower + right_cir_lower);

            float left_cir_upper = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH3() / 10) * animal.GetScale()));
            float right_cir_upper = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH3() / 10) * animal.GetScale()));
            float cir_upper = Utils.Round(left_cir_upper + right_cir_upper);

            int noPoints = animal.GetLeftAntler().GetPoints().Count > animal.GetRightAntler().GetPoints().Count ? animal.GetLeftAntler().GetPoints().Count : animal.GetRightAntler().GetPoints().Count;
            float points = Utils.Round(avg_main_points + avg_lgn_tines + avg_lgn_palms + avg_wid_palms + avg_cir + cir_lower + cir_upper + noPoints);


            return points;
        }
    }
}