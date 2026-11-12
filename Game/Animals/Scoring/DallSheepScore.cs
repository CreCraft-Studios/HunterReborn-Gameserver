namespace CreCraftStudios.HunterReborn.Gameserver.Game.Animals.Scoring
{
    public class DallSheepScore
    {
        public static float GetScore(ScoreInfo scoreInfo) {
            Animal animal = scoreInfo.GetAnimal();

            float l_length = Utils.Round(((int)Math.Floor((animal.GetLeftAntler().GetPoints()[0].GetLength() * animal.GetScale()))) / Utils.INCH);
            float r_length = Utils.Round(((int)Math.Floor((animal.GetRightAntler().GetPoints()[0].GetLength() * animal.GetScale()))) / Utils.INCH);

            float l_d1 = Utils.Round(((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH1() * animal.GetScale()))) / Utils.INCH);
            float l_d2 = Utils.Round(((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH2() * animal.GetScale()))) / Utils.INCH);
            float l_d3 = Utils.Round(((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH3() * animal.GetScale()))) / Utils.INCH);
            float l_d4 = Utils.Round(((int)Math.Floor((animal.GetLeftAntler().GetCircumferenceH4() * animal.GetScale()))) / Utils.INCH);

            float r_d1 = Utils.Round(((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH1() * animal.GetScale()))) / Utils.INCH);
            float r_d2 = Utils.Round(((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH2() * animal.GetScale()))) / Utils.INCH);
            float r_d3 = Utils.Round(((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH3() * animal.GetScale()))) / Utils.INCH);
            float r_d4 = Utils.Round(((int)Math.Floor((animal.GetRightAntler().GetCircumferenceH4() * animal.GetScale()))) / Utils.INCH);

            float d1_dif = Math.Abs(l_d1 - r_d1);
            float d2_dif = Math.Abs(l_d2 - r_d2);
            float d3_dif = Math.Abs(l_d3 - r_d3);
            float d4_dif = Math.Abs(l_d4 - r_d4);

            float total = l_length + r_length
                + l_d1 + l_d2 + l_d3 + l_d4
                + r_d1 + r_d2 + r_d3 + r_d4;

            total = total - d1_dif - d2_dif - d3_dif - d4_dif;
            return Utils.Round(total);
        }
    }
}