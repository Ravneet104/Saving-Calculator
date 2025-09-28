using SplashKitSDK;
using static SplashKitSDK.SplashKit;

// defining varibles 
string title;
int dollarsWantToSave, dollarInBank, dollarCouldBeSaved, outputDollar, weekDuration, outputWeek;

// taking arguments from user 
WriteLine("For what are you saving for: ");
title = ReadLine();

WriteLine("How much you need to save: ");
dollarsWantToSave = Convert.ToInt32(ReadLine());

WriteLine("How long before the purchase: ");
weekDuration = Convert.ToInt32(ReadLine());

WriteLine("How much do you have already: ");
dollarInBank = Convert.ToInt32(ReadLine());

WriteLine("How much can you save each week: ");
dollarCouldBeSaved = Convert.ToInt32(ReadLine());


// writing logic and output 

// for dollar output 
outputDollar = (dollarsWantToSave - dollarInBank) / weekDuration;
WriteLine($"For the {title},  you need to save {outputDollar} dollars a week");

// for week output 
outputWeek = (dollarsWantToSave - dollarInBank) / dollarCouldBeSaved;
WriteLine($"Based on current savings you will need {outputWeek} weeks to save {dollarsWantToSave - dollarInBank} dollars");
// made by ravneet singh. 1


