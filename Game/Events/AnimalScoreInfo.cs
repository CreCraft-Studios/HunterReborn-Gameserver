using CreCraftStudios.HunterReborn.Gameserver.Enums;
using CreCraftStudios.HunterReborn.Gameserver.Game.Animals;
using CreCraftStudios.HunterReborn.Gameserver.Game.Player;
using System.Text.Json.Nodes;

namespace CreCraftStudios.HunterReborn.Gameserver.Game.Events
{
    public class AnimalScoreInfo : Event
    {
        public AnimalScoreInfo() : base(22)
        {
        }

        public override async Task<bool> Handle(Profile profile, JsonObject json, JsonArray updates)
        {
#if DEBUG
            GameManager.Get().logger.LogDebug($"[AnimalScoreInfo] Json data for animal: \n\n{json}");
#endif

            Session session = GameManager.Get().GetSessionFromProfile(profile);
            if (session == null)
                return false;

            if (json["individual"] is not JsonValue indiv || !indiv.TryGetValue<int>(out _))
                return false;

            int individual = json["individual"]!.GetValue<int>();
            if (!session.DoesAnimalExist(individual) || session.GetAnimal(individual).GetAnimalId() != AnimalId.NONE)
            {
                Animal animal = (session.DoesAnimalExist(individual) && session.GetAnimal(individual).GetAnimalId() != AnimalId.NONE) ? session.GetAnimal(individual) : new(individual);

                if (json["age_rings"] is JsonValue _age_rings && _age_rings.TryGetValue<int>(out int age_rings))
                    animal.SetAgeRings(age_rings);

                if (json["beard"] is JsonValue _beard && _beard.TryGetValue<int>(out int beard))
                    animal.SetBeard(beard);

                if (json["color"] is JsonValue _color && _color.TryGetValue<int>(out int color))
                    animal.SetColor(color);

                if (json["coronets"] is JsonValue _coronets && _coronets.TryGetValue<int>(out int coronets))
                    animal.SetCoronets(coronets);

                if (json["greatest_spread"] is JsonValue _greatest_spread && _greatest_spread.TryGetValue<int>(out int greatest_spread))
                    animal.SetGreatestSpread(greatest_spread);

                if (json["horn_curve"] is JsonValue _horn_curve && _horn_curve.TryGetValue<int>(out int horn_curve))
                    animal.SetHornCurve(horn_curve);

                if (json["inside_spread_of_main_beams"] is JsonValue _inside_spread_of_main_beams && _inside_spread_of_main_beams.TryGetValue<int>(out int inside_spread_of_main_beams))
                    animal.SetInsideSpreadOfMainBeams(inside_spread_of_main_beams);

                if (json["left_spur"] is JsonValue _left_spur && _left_spur.TryGetValue<int>(out int left_spur))
                    animal.SetLeftSpur(left_spur);

                if (json["pearling"] is JsonValue _pearling && _pearling.TryGetValue<int>(out int pearling))
                    animal.SetPearling(pearling);

                if (json["right_spur"] is JsonValue _right_spur && _right_spur.TryGetValue<int>(out int right_spur))
                    animal.SetRightSpur(right_spur);

                if (json["tail"] is JsonValue _tail && _tail.TryGetValue<int>(out int tail))
                    animal.SetTail(tail);

                if (json["tip_to_tip_spread"] is JsonValue _tip_to_tip_spread && _tip_to_tip_spread.TryGetValue<int>(out int tip_to_tip_spread))
                    animal.SetTipToTipSpread(tip_to_tip_spread);

                if (json["volume"] is JsonValue _volume && _volume.TryGetValue<int>(out int volume))
                    animal.SetVolume(volume);

                if (json["left_antler"] is JsonObject _left_antler)
                    animal.SetLeftAntler(this.GenerateAntler(_left_antler));

                if (json["right_antler"] is JsonObject _right_antler)
                    animal.SetRightAntler(this.GenerateAntler(_right_antler));

                session.AddAnimal(animal);
            }

            return true;
        }

        private Animal.Antler GenerateAntler(JsonObject jsonAntler)
        {
            Animal.Antler antler = new();

            if (jsonAntler["average_radius"] is JsonValue _average_radius && _average_radius.TryGetValue<int>(out int average_radius))
                antler.SetAverageRadius(average_radius);

            if (jsonAntler["brow_palm_width"] is JsonValue _brow_palm_width && _brow_palm_width.TryGetValue<int>(out int brow_palm_width))
                antler.SetBrowPalmWidth(brow_palm_width);

            if (jsonAntler["circumference_h1"] is JsonValue _circumference_h1 && _circumference_h1.TryGetValue<int>(out int circumference_h1))
                antler.SetCircumferenceH1(circumference_h1);

            if (jsonAntler["circumference_h2"] is JsonValue _circumference_h2 && _circumference_h2.TryGetValue<int>(out int circumference_h2))
                antler.SetCircumferenceH2(circumference_h2);

            if (jsonAntler["circumference_h3"] is JsonValue _circumference_h3 && _circumference_h3.TryGetValue<int>(out int circumference_h3))
                antler.SetCircumferenceH3(circumference_h3);

            if (jsonAntler["circumference_h4"] is JsonValue _circumference_h4 && _circumference_h4.TryGetValue<int>(out int circumference_h4))
                antler.SetCircumferenceH4(circumference_h4);

            if (jsonAntler["nof_brow_points"] is JsonValue _nof_brow_points && _nof_brow_points.TryGetValue<int>(out int nof_brow_points))
                antler.SetNofBrowPoints(nof_brow_points);

            if (jsonAntler["nof_points_excluding_brows"] is JsonValue _nof_points_excluding_brows && _nof_points_excluding_brows.TryGetValue<int>(out int nof_points_excluding_brows))
                antler.SetNofPointsExcludingBrows(nof_points_excluding_brows);

            if (jsonAntler["palm_length"] is JsonValue _palm_length && _palm_length.TryGetValue<int>(out int palm_length))
                antler.SetPalmLength(palm_length);

            if (jsonAntler["palm_width"] is JsonValue _palm_width && _palm_width.TryGetValue<int>(out int palm_width))
                antler.SetPalmWidth(palm_width);

            if (jsonAntler["right_most_root_joint_pos_x"] is JsonValue _right_most_root_joint_pos_x && _right_most_root_joint_pos_x.TryGetValue<int>(out int right_most_root_joint_pos_x))
                antler.SetRightMostRootJointPosX(right_most_root_joint_pos_x);

            if (jsonAntler["top_palm_length"] is JsonValue _top_palm_length && _top_palm_length.TryGetValue<int>(out int top_palm_length))
                antler.SetTopPalmLength(top_palm_length);

            if (jsonAntler["top_palm_width"] is JsonValue _top_palm_width && _top_palm_width.TryGetValue<int>(out int top_palm_width))
                antler.SetTopPalmWidth(top_palm_width);

            if (jsonAntler["abnormals"] is JsonArray _abnormals)
                antler.SetAbnormal(_abnormals.Select(n => n!["length"]!.GetValue<int>()).ToList());

            if (jsonAntler["crowns"] is JsonArray _crowns)
                antler.SetCrowns(_crowns.Select(n => n!["length"]!.GetValue<int>()).ToList());

            if (jsonAntler["points"] is JsonArray _points)
                this.GeneratePoints(antler, _points);

            return antler;
        }

        private void GeneratePoints(Animal.Antler antler, JsonArray array) {
            foreach (JsonObject j in array) {
                if (j["length"] is JsonValue _length && _length.TryGetValue<int>(out int length) && j["type"] is JsonValue _type && _type.TryGetValue<int>(out int @type))
                    antler.AddPoints(new Animal.Points(length, @type));
            }
        }
    }
}