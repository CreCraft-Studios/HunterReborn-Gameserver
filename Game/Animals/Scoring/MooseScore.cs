namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class MooseScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float spread = Utils.Round((int)Math.Floor((animal.GetGreatestSpread() / Utils.INCH) * animal.GetScale()));

            int abnormalPoints = animal.GetLeftAntler().GetAbnomalList().Count + animal.GetRightAntler().GetAbnomalList().Count;

            int left_total_points = animal.GetLeftAntler().GetPoints().Count;
            int right_total_points = animal.GetRightAntler().GetPoints().Count;
            int total_points_dif = Math.Abs(left_total_points - right_total_points);

            float left_wid_palm = Utils.Round((int)Math.Floor((animal.GetLeftAntler().GetPalmWidth() / Utils.INCH) * animal.GetScale()));
            float right_wid_palm = Utils.Round((int)Math.Floor((animal.GetRightAntler().GetPalmWidth() / Utils.INCH) * animal.GetScale()));
            float wid_palm_dif = Utils.Round(Math.Abs(left_wid_palm - right_wid_palm));

            float left_lng_palm = Utils.Round((int)Math.Floor(((animal.GetLeftAntler().GetPalmLength() + animal.GetLeftAntler().GetBrowPalmWidth()) / Utils.INCH) * animal.GetScale()));
            float right_lng_palm = Utils.Round((int)Math.Floor(((animal.GetRightAntler().GetPalmLength() + animal.GetRightAntler().GetBrowPalmWidth()) / Utils.INCH) * animal.GetScale()));
            float lng_palm_dif = Utils.Round(Math.Abs(left_lng_palm - right_lng_palm));

            float left_cir = Utils.Round((int)Math.Floor((Utils.GetSmallestCircumference(animal.GetLeftAntler()) / Utils.INCH) * animal.GetScale()));
            float right_cir = Utils.Round((int)Math.Floor((Utils.GetSmallestCircumference(animal.GetRightAntler()) / Utils.INCH) * animal.GetScale()));
            float cir_dif = Utils.Round(Math.Abs(left_cir - right_cir));

            float left_total = left_total_points + left_wid_palm + left_lng_palm + left_cir;
            float right_total = right_total_points + right_wid_palm + right_lng_palm + right_cir;
            float total_dif = abnormalPoints + total_points_dif + wid_palm_dif + lng_palm_dif + cir_dif;

            float total = (spread + left_total + right_total) - total_dif;
            return Utils.Round(total);

        }
    }
}