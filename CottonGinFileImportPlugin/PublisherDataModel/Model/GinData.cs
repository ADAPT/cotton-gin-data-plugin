using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace CottonGinFileImportPlugin.PublisherDataModel
{
    public class GinData : BaseObject
    {
        public List<GinRecord> GinRecords { get; set; }

        public GinData()
        {
            GinRecords = new List<GinRecord>();
        }
    }

    public class GinRecord
    {
        public string LoadID { get; set; } //G_LOAD_ID_NA (ContextItem)
        public string LoadModuleSetID { get; set; } //G_LOAD_MODULESETID_NA (ContextItem)
        public string BaleModuleID { get; set; } //G_BALE_MODULEID_NA (ContextItem)
        public string ModuleType { get; set; } //G_MODULE_TYPE_NA (ContextItem)
        public string LoadWeight { get; set; } //G_LOAD_WT_NA_C (Observation)
        public string ModuleWeight { get; set; } //G_MODULE_WT_NA (Observation)
        public string ModuleWeightPredicted { get; set; } //G_MODULE_WT_NA_P (Observation)
        public string LoadFiberWeightPredicted { get; set; } //G_LOAD_FIBERWT_NA_P (Observation)
        public string ModuleFiberWeightPredicted { get; set; } //G_MODULE_FIBERWT_NA_P (Observation)
        public string LoadFiberPercent { get; set; } //G_LOAD_FIBERPERCENT_NA_C (Observation)
        public string LoadFiberPercentPredicted { get; set; } //G_LOAD_FIBERPERCENT_NA_P (Observation)
        public string ModuleFiberPercent { get; set; } //G_MODULE_FIBERPERCENT_NA_C (Observation)
        public string ModuleFiberPercentPredicted { get; set; } //G_MODULE_FIBERPERCENT_NA_P (Observation)
        public string Grower { get; set; } //G_GROWER_NAME_NA
        public string Farm { get; set; } //G_FARM_NAME_NA
        public string Field { get; set; } //G_FIELD_NAME_NA
        public string CropCultivar { get; set; } //G_CULTIVAR_NAME_NA (ObsCodeComponent)
        public string GinCode { get; set; } //G_PBI_CLSOFFGIN_NA (Observation)
        public string GinSerial { get; set; } //G_PBI_GINSERIAL_NA (Observation)
        public string GinDate { get; set; } //G_BALE_DATE_BH
        public string GinLocalTime { get; set; } //G_BALE_TIME_BH
        public string GinBaleProcessTime { get; set; } //G_BALE_PROCESS_TIME_C (Observation)
        public string GinBaleProcessTimeSecondsPredicted { get; set; } //G_BALETIME_SECX_PR[n*] (Observation)
        public string GinBaleProcessTimeSeconds { get; set; } //G_BALETIME_SECY_BH[n*] (Observation)
        public string GinBalesPerHourPredicted { get; set; } //G_BALE_AVGRATEX_PR_C[n *] (Observation)
        public string GinBalesPerHour { get; set; } //G_BALE_AVGRATEY_BH_C[n*] (Observation)
        public string MoistureContentFeeder { get; set; } //G_SEEDCOT_MC_MF (Observation)
        public string MoistureContentPregs { get; set; } //G_SEEDCOT_MC_PREGS (Observation)
        public string BaleWeightGross { get; set; } //G_BALE_GROSSWT_BH (Observation)
        public string BaleWeightNet { get; set; } //G_BALE_NETWT_BH_C (Observation)
        public string TareWeightPredicted { get; set; } //G_BALE_TAREWT_BH_P (Observation)
        public string Comments { get; set; } //G_LOG_COMMENT_NA (ContextItem)
        public string FiberPremaMoistureContent { get; set; } //G_FIBER_MC_PREMA (Observation)
        public string MoistureContentSeed { get; set; } //G_SEED_MC_POSTGS (Observation)
        public string MoistureContentSeedPredicted { get; set; } //G_SEED_MC_FIELD_P (Observation)
        public string SeedWeight { get; set; } //G_SEED_WT_POSTGS (Observation)
        public string SeedWeightPredicted { get; set; } //G_SEED_WT_POSTGS_P (Observation)
        public string BaleMoistureContent { get; set; } //G_BALE_MC_BH (Observation)
        public string BaleFuelDryer { get; set; } //G_BALEFUEL_GAL_DRYER (Observation)
        public string BaleFuelDryerPredicted { get; set; } //G_BALEFUEL_GAL_DRYER_P (Observation)
        public string BaleFuelCostDryer { get; set; } //G_BALEFUEL_COST_DRYER (Observation)
        public string BaleFuelCostDryerPredicted { get; set; } //G_BALEFUEL_COST_DRYER_P (Observation)
        public string BaleFuelMoistureAdded { get; set; } //G_BALEFUEL_GAL_MOISTADD (Observation)
        public string BaleFuelMoistureAddedPredicted { get; set; } //G_BALEFUEL_GAL_MOISTADD_P (Observation)
        public string BaleFuelCostMoistureAdd { get; set; } //G_BALEFUEL_COST_MOISTAD (Observation)
        public string BaleFuelCostMoistureAddPredicted { get; set; } //G_BALEFUEL_COST_MOISTAD_P (Observation)
        public string TotalFuelUse { get; set; } //G_BALEFUEL_TOTALGAL_NA (Observation)
        public string TotalFuelUsePredicted { get; set; } //G_BALEFUEL_TOTALGAL_NA_P (Observation)
        public string TotalFuelCost { get; set; } //G_BALEFUEL_TOTALCOST_NA (Observation)
        public string TotalFuelCostPredicted { get; set; } //G_BALEFUEL_TOTALCOST_NA_P (Observation)
        public string BaleElectricPower { get; set; } //G_BALE_ELECPOWER_GP (Observation)
        public string BaleElectricEnergy { get; set; } //G_BALE_ELECENERGY_GP (Observation)
        public string BaleElectricEnergyPredicted { get; set; } //G_BALE_ELECENERGY_GP_P (Observation)
        public string MoteWeight { get; set; } //G_MOTE_WT_PREMP (Observation)
        public string MoteWeightPost { get; set; } //G_MOTE_WT_POSTMP_C (Observation)
        public string MoteWeightPostPredicted { get; set; } //G_MOTE_WT_POSTMP_P (Observation)
        public string TrashWeightPile { get; set; } //G_TRASH_WT_PILE (Observation)
        public string TrashWeightPilePredicted { get; set; } //G_TRASH_WT_PILE_P (Observation)
        public string ModuleColorGrade { get; set; } //G_MODULE_COLORGRADE_MF (Observation)
        public string ModuleLeafGrade { get; set; } //G_MODULE_LEAFGRADE_MF (Observation)
        public string BaleColorGrade { get; set; } //G_BALE_COLORGRADE_BH (Observation)
        public string BaleLeafGrade { get; set; } //G_BALE_LEAFGRADE_BH (Observation)
    }

    public class FlatFileHelper
    {
        public static GinData ConvertFlatFileToGinModel(string input)
        {
            GinData ginData = new GinData();
            GinRecord ginRecord = new GinRecord();

            string[] result = input.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            //skip the header record
            int startingRecord = 2;

            for (int i = startingRecord; i <= result.GetUpperBound(0); i++)
            {
                string j = result[i].ToString();
                string[] currentRecord = j.Split(',');

                ginRecord.LoadID = "";
                if (currentRecord[0].Length > 0) { ginRecord.LoadID = currentRecord[0]; }

                ginRecord.LoadModuleSetID = "";
                if (currentRecord[1].Length > 0) { ginRecord.LoadModuleSetID = currentRecord[1]; }
                
                ginRecord.BaleModuleID = "";
                if (currentRecord[2].Length > 0) { ginRecord.BaleModuleID = currentRecord[2]; }
                
                ginRecord.ModuleType = "";
                if (currentRecord[3].Length > 0) { ginRecord.ModuleType = currentRecord[3]; }
                
                ginRecord.LoadWeight = "";
                if (currentRecord[4].Length > 0) { ginRecord.LoadWeight = currentRecord[4]; }
                
                ginRecord.ModuleWeight = "";
                if (currentRecord[5].Length > 0) { ginRecord.ModuleWeight = currentRecord[5]; }
                
                ginRecord.ModuleWeightPredicted = "";
                if (currentRecord[6].Length > 0) { ginRecord.ModuleWeightPredicted = currentRecord[6]; }
                
                ginRecord.LoadFiberWeightPredicted = "";
                if (currentRecord[7].Length > 0) { ginRecord.LoadFiberWeightPredicted = currentRecord[7]; }
                
                ginRecord.ModuleFiberWeightPredicted = "";
                if (currentRecord[8].Length > 0) { ginRecord.ModuleFiberWeightPredicted = currentRecord[8]; }
                
                ginRecord.LoadFiberPercent = "";
                if (currentRecord[9].Length > 0) { ginRecord.LoadFiberPercent = currentRecord[9]; }

                ginRecord.LoadFiberPercentPredicted = "";
                if (currentRecord[10].Length > 0) { ginRecord.LoadFiberPercentPredicted = currentRecord [10]; }

                ginRecord.ModuleFiberPercent = "";
                if (currentRecord[11].Length > 0) { ginRecord.ModuleFiberPercent = currentRecord [11]; }

                ginRecord.ModuleFiberPercentPredicted = "";
                if (currentRecord[12].Length > 0) { ginRecord.ModuleFiberPercentPredicted = currentRecord[12]; }
                
                ginRecord.Grower = "";
                if (currentRecord[13].Length > 0) { ginRecord.Grower = currentRecord[13]; }

                ginRecord.Farm = "";
                if (currentRecord[14].Length > 0) { ginRecord.Farm = currentRecord[14]; }

                ginRecord.Field = "";
                if (currentRecord[15].Length > 0) { ginRecord.Field = currentRecord[15]; }
                
                ginRecord.CropCultivar = "";
                if (currentRecord[16].Length > 0) { ginRecord.CropCultivar = currentRecord[16]; }
                
                ginRecord.GinCode = "";
                if (currentRecord[17].Length > 0) { ginRecord.GinCode = currentRecord[17]; }

                ginRecord.GinSerial = "";
                if (currentRecord[18].Length > 0) { ginRecord.GinSerial = currentRecord[18]; }

                ginRecord.GinDate = "";
                if (currentRecord[19].Length > 0) { ginRecord.GinDate = currentRecord[19]; }

                ginRecord.GinLocalTime = "";
                if (currentRecord[20].Length > 0) { ginRecord.GinLocalTime = currentRecord[20]; }
                
                ginRecord.GinBaleProcessTime = "";
                if (currentRecord[21].Length > 0) { ginRecord.GinBaleProcessTime = currentRecord[21]; }
                
                ginRecord.GinBaleProcessTimeSecondsPredicted = "";
                if (currentRecord[22].Length > 0) { ginRecord.GinBaleProcessTimeSecondsPredicted = currentRecord[22]; }
                
                ginRecord.GinBaleProcessTimeSeconds = "";
                if (currentRecord[23].Length > 0) { ginRecord.GinBaleProcessTimeSeconds = currentRecord[23]; }
                
                ginRecord.GinBalesPerHourPredicted = "";
                if (currentRecord[24].Length > 0) { ginRecord.GinBalesPerHourPredicted = currentRecord[24]; }
                
                ginRecord.GinBalesPerHour = "";
                if (currentRecord[25].Length > 0) { ginRecord.GinBalesPerHour = currentRecord[25]; }
                
                ginRecord.MoistureContentFeeder = "";
                if (currentRecord[26].Length > 0) { ginRecord.MoistureContentFeeder = currentRecord[26]; }
                
                ginRecord.MoistureContentPregs = "";
                if (currentRecord[27].Length > 0) { ginRecord.MoistureContentPregs = currentRecord[27]; }
                
                ginRecord.BaleWeightGross = "";
                if (currentRecord[28].Length > 0) { ginRecord.BaleWeightGross = currentRecord[28]; }
                
                ginRecord.BaleWeightNet = "";
                if (currentRecord[29].Length > 0) { ginRecord.BaleWeightNet = currentRecord[29]; }
                
                ginRecord.TareWeightPredicted = "";
                if (currentRecord[30].Length > 0) { ginRecord.TareWeightPredicted = currentRecord[30]; }
                
                ginRecord.Comments = "";
                if (currentRecord[31].Length > 0) { ginRecord.Comments = currentRecord[31]; }
                
                ginRecord.FiberPremaMoistureContent = "";
                if (currentRecord[32].Length > 0) { ginRecord.FiberPremaMoistureContent = currentRecord[32]; }
                
                ginRecord.MoistureContentSeed = "";
                if (currentRecord[33].Length > 0) { ginRecord.MoistureContentSeed = currentRecord[33]; }
                
                ginRecord.MoistureContentSeedPredicted = "";
                if (currentRecord[34].Length > 0) { ginRecord.MoistureContentSeedPredicted = currentRecord[34]; }
                
                ginRecord.SeedWeight = "";
                if (currentRecord[35].Length > 0) { ginRecord.SeedWeight = currentRecord[35]; }
                
                ginRecord.SeedWeightPredicted = "";
                if (currentRecord[36].Length > 0) { ginRecord.SeedWeightPredicted = currentRecord[36]; }
                
                ginRecord.BaleMoistureContent = "";
                if (currentRecord[37].Length > 0) { ginRecord.BaleMoistureContent = currentRecord[37]; }
                
                ginRecord.BaleFuelDryer = "";
                if (currentRecord[38].Length > 0) { ginRecord.BaleFuelDryer = currentRecord[38]; }
                
                ginRecord.BaleFuelDryerPredicted = "";
                if (currentRecord[39].Length > 0) { ginRecord.BaleFuelDryerPredicted = currentRecord[39]; }
                
                ginRecord.BaleFuelCostDryer = "";
                if (currentRecord[40].Length > 0) { ginRecord.BaleFuelCostDryer = currentRecord[40]; }
                
                ginRecord.BaleFuelCostDryerPredicted = "";
                if (currentRecord[41].Length > 0) { ginRecord.BaleFuelCostDryerPredicted = currentRecord[41]; }
                
                ginRecord.BaleFuelMoistureAdded = "";
                if (currentRecord[42].Length > 0) { ginRecord.BaleFuelMoistureAdded = currentRecord[42]; }
                
                ginRecord.BaleFuelMoistureAddedPredicted = "";
                if (currentRecord[43].Length > 0) { ginRecord.BaleFuelMoistureAddedPredicted = currentRecord[43]; }
                
                ginRecord.BaleFuelCostMoistureAdd = "";
                if (currentRecord[44].Length > 0) { ginRecord.BaleFuelCostMoistureAdd = currentRecord[44]; }
                
                ginRecord.BaleFuelCostMoistureAddPredicted = "";
                if (currentRecord[45].Length > 0) { ginRecord.BaleFuelCostMoistureAddPredicted = currentRecord[45]; }
                
                ginRecord.TotalFuelUse = "";
                if (currentRecord[46].Length > 0) { ginRecord.TotalFuelUse = currentRecord[46]; }
                
                ginRecord.TotalFuelUsePredicted = "";
                if (currentRecord[47].Length > 0) { ginRecord.TotalFuelUsePredicted = currentRecord[47]; }
                
                ginRecord.TotalFuelCost = "";
                if (currentRecord[48].Length > 0) { ginRecord.TotalFuelCost = currentRecord[48]; }
                
                ginRecord.TotalFuelCostPredicted = "";
                if (currentRecord[49].Length > 0) { ginRecord.TotalFuelCostPredicted = currentRecord[49]; }
                
                ginRecord.BaleElectricPower = "";
                if (currentRecord[50].Length > 0) { ginRecord.BaleElectricPower = currentRecord[50]; }
                
                ginRecord.BaleElectricEnergy = "";
                if (currentRecord[51].Length > 0) { ginRecord.BaleElectricEnergy = currentRecord[51]; }
                
                ginRecord.BaleElectricEnergyPredicted = "";
                if (currentRecord[52].Length > 0) { ginRecord.BaleElectricEnergyPredicted = currentRecord[52]; }
                
                ginRecord.MoteWeight = "";
                if (currentRecord[53].Length > 0) { ginRecord.MoteWeight = currentRecord[53]; }
                
                ginRecord.MoteWeightPost = "";
                if (currentRecord[54].Length > 0) { ginRecord.MoteWeightPost = currentRecord[54]; }
                
                ginRecord.MoteWeightPostPredicted = "";
                if (currentRecord[55].Length > 0) { ginRecord.MoteWeightPostPredicted = currentRecord[55]; }
                
                ginRecord.TrashWeightPile = "";
                if (currentRecord[56].Length > 0) { ginRecord.TrashWeightPile = currentRecord[56]; }
                
                ginRecord.TrashWeightPilePredicted = "";
                if (currentRecord[57].Length > 0) { ginRecord.TrashWeightPilePredicted = currentRecord[57]; }
                
                ginRecord.ModuleColorGrade = "";
                if (currentRecord[58].Length > 0) { ginRecord.ModuleColorGrade = currentRecord[58]; }
                
                ginRecord.ModuleLeafGrade = "";
                if (currentRecord[59].Length > 0) { ginRecord.ModuleLeafGrade = currentRecord[59]; }
                
                ginRecord.BaleColorGrade = "";
                if (currentRecord[60].Length > 0) { ginRecord.BaleColorGrade = currentRecord[60]; }
                
                ginRecord.BaleLeafGrade = "";
                if (currentRecord[61].Length > 0) { ginRecord.BaleLeafGrade = currentRecord[61]; }

                ginData.GinRecords.Add(ginRecord);
            }

            return ginData;
        }

        public static GinData ConvertJsonToGinModel(string input)
        {
            GinData ginData = new GinData();

            Root hidJsonObj = JsonConvert.DeserializeObject<Root>(input);

            if (hidJsonObj.values == null)
            {
                Value hidJsonValObj = JsonConvert.DeserializeObject<Value>(input);
                GinRecord hrec = LoadGinRecordFromJsonModel(hidJsonValObj);
                ginData.GinRecords.Add(hrec);
            }
            else
            {
                foreach (Value val in hidJsonObj.values)
                {
                    GinRecord hrec = LoadGinRecordFromJsonModel(val);
                    ginData.GinRecords.Add(hrec);
                }
            }

            return ginData;
        }

        public static GinRecord LoadGinRecordFromJsonModel(Value val)
        {
            GinRecord ginRecord = new GinRecord();

            //ginRecord.LoadID = "";
            //if (val.moduleId.Length > 0) { ginRecord.LoadID = val.moduleId; }

            //ginRecord.LoadItemCount = "";
            //if (val.moduleSerialNumber.ToString().Length > 0) { ginRecord.LoadItemCount = val.moduleSerialNumber.ToString(); }

            //ginRecord.PackageType = "";
            //if (val.dropLocation.lat.ToString().Length > 0) { ginRecord.PackageType = val.dropLocation.lat.ToString(); }

            //ginRecord.Lon = "";
            //if (val.dropLocation.lon.ToString().Length > 0) { ginRecord.Lon = val.dropLocation.lon.ToString(); }

            //ginRecord.GMTDate = "";
            //if (val.wrapDateTime.ToString().Length > 0) { ginRecord.GMTDate = val.wrapDateTime.ToString(); }

            ////ginRecord.GMTTime = "";
            ////if (currentRecord[5].Length > 0) { ginRecord.GMTTime = currentRecord[5]; }

            //ginRecord.TagCount = "";
            //if (val.tagCount.ToString().Length > 0) { ginRecord.TagCount = val.tagCount.ToString(); }

            ////ginRecord.Client = "";
            ////if (val..Length > 0) { ginRecord.Client = currentRecord[7]; }

            ////ginRecord.Farm = "";
            ////if (currentRecord[8].Length > 0) { ginRecord.Farm = currentRecord[8]; }

            ////ginRecord.Field = "";
            ////if (currentRecord[9].Length > 0) { ginRecord.Field = currentRecord[9]; }

            //ginRecord.Variety = "";
            //if (val.varietyName.Length > 0) { ginRecord.Variety = val.varietyName; }

            //ginRecord.MachinePIN = "";
            //if (val.machinePin.Length > 0) { ginRecord.MachinePIN = val.machinePin; }

            //ginRecord.Operator = "";
            //if (val.@operator.Length > 0) { ginRecord.Operator = val.@operator; }

            //ginRecord.GinID = "";
            //if (val.ginId.Length > 0) { ginRecord.GinID = val.ginId; }

            //ginRecord.ProducerID = "";
            //if (val.producerId.Length > 0) { ginRecord.ProducerID = val.producerId; }

            ////ginRecord.FieldArea = "";
            ////if (val.incrementalArea.Length > 0) { ginRecord.FieldArea = val.incrementalArea; }

            ////ginRecord.SeasonTotalModules = "";
            ////if (val..Length > 0) { ginRecord.SeasonTotalModules = currentRecord[17]; }

            //ginRecord.Moisture = "";
            //if (val.moisture.value.ToString().Length > 0) { ginRecord.Moisture = val.moisture.value.ToString(); }

            //ginRecord.Diameter = "";
            //if (val.diameter.value.ToString().Length > 0) { ginRecord.Diameter = val.diameter.value.ToString(); }

            //ginRecord.Weight = "";
            //if (val.weight.value.ToString().Length > 0) { ginRecord.Weight = val.weight.value.ToString(); }

            ////ginRecord.FieldTotal = "";
            ////if (val.Length > 0) { ginRecord.FieldTotal = currentRecord[23]; }

            //ginRecord.IncrementalArea = "";
            //if (val.incrementalArea.value.ToString().Length > 0) { ginRecord.FieldArea = val.incrementalArea.value.ToString(); }

            ////ginRecord.LocalDate = "";
            ////if (currentRecord[25].Length > 0) { ginRecord.LocalDate = currentRecord[25]; }

            //ginRecord.Comment = "";
            //if (val.comment.Length > 0) { ginRecord.Comment = val.comment; }

            return ginRecord;
        }

        public static void ConvertFlatFileToCustomModel(string input, Data data)
        {
            string[] result = input.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            //skip the header record
            int startingRecord = 2;

            for (int i = startingRecord; i <= result.GetUpperBound(0); i++)
            {
                string j = result[i].ToString();
                string[] currentRecord = j.Split(',');

                if (currentRecord[0].Equals(("Module ID")))
                {
                    continue;
                }

                //Load client if it doesn't yet exist.
                bool containsClient = false;
                foreach (Client currentClient in data.Clients)
                {
                    if (currentClient.Name == currentRecord[7])
                    {
                        containsClient = true;
                        break;
                    }
                }

                if (!containsClient)
                {
                    Client client = new Client();
                    client.Name = currentRecord[7];
                    data.Clients.Add(client);
                }

                //Load the farm for the current client
                bool containsFarm = false;
                foreach (Client currentClient in data.Clients)
                {
                    if (currentClient.Name == currentRecord[7])
                    {
                        foreach (Farm currentFarm in currentClient.Farms)
                        {
                            if (currentFarm.Name == currentRecord[8])
                            {
                                containsFarm = true;
                                break;
                            }
                        }

                        if (!containsFarm)
                        {
                            Farm farm = new Farm();
                            farm.Name = currentRecord[8];
                            currentClient.Farms.Add(farm);
                        }
                    }
                }

                //Load the field for the current farm
                bool containsField = false;
                foreach (Client currentClient in data.Clients)
                {
                    if (currentClient.Name == currentRecord[7])
                    {
                        foreach (Farm currentFarm in currentClient.Farms)
                        {
                            if (currentFarm.Name == currentRecord[8])
                            {
                                foreach (Field currentField in currentFarm.Fields)
                                {
                                    if (currentField.Name == currentRecord[9])
                                    {
                                        containsField = true;
                                        break;
                                    }
                                }

                                if (!containsField)
                                {
                                    Field field = new Field();
                                    field.Name = currentRecord[9];
                                    currentFarm.Fields.Add(field);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}