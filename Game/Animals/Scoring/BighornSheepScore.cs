namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class BighornSheepScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float left_horn_length = Utils.Round(animal.GetLeftAntler().GetPoints()[0].GetLength() / Utils.INCH);
            float right_horn_length = Utils.Round(animal.GetRightAntler().GetPoints()[0].GetLength() / Utils.INCH);

            float left_cir_base = Utils.Round(animal.GetLeftAntler().GetCircumferenceH1() / Utils.INCH);
            float left_cir_1 = Utils.Round(animal.GetLeftAntler().GetCircumferenceH2() / Utils.INCH);
            float left_cir_2 = Utils.Round(animal.GetLeftAntler().GetCircumferenceH3() / Utils.INCH);
            float left_cir_3 = Utils.Round(animal.GetLeftAntler().GetCircumferenceH4() / Utils.INCH);

            float right_cir_base = Utils.Round(animal.GetRightAntler().GetCircumferenceH1() / Utils.INCH);
            float right_cir_1 = Utils.Round(animal.GetRightAntler().GetCircumferenceH2() / Utils.INCH);
            float right_cir_2 = Utils.Round(animal.GetRightAntler().GetCircumferenceH3() / Utils.INCH);
            float right_cir_3 = Utils.Round(animal.GetRightAntler().GetCircumferenceH4() / Utils.INCH);

            float base_dif = Math.Abs(left_cir_base - right_cir_base);
            float c1_dif = Math.Abs(left_cir_1 - right_cir_1);
            float c2_dif = Math.Abs(left_cir_2 - right_cir_2);
            float c3_dif = Math.Abs(left_cir_3 - right_cir_3);

            float score = left_horn_length + right_horn_length + left_cir_base + left_cir_1 + left_cir_2 + left_cir_3 + right_cir_base + right_cir_1 + right_cir_2 + right_cir_3;
            score = score - (base_dif + c1_dif + c2_dif + c3_dif);
            return Utils.Round(score);
        }
    }
}