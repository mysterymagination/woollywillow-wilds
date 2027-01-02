using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using WildsAdv;
using System;

public class TreasureTextTestScript
{
    /// <summary>
    /// Tests that the simplest well-formed mood annotated text produces the expected Contents array.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationSimplestHappyPath()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/SingleSentence_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.GetCurrentPage().Count, Is.EqualTo(1));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Enthusiastic, "She's so pretty!");
        Assert.That(systemUnderText.ToString(), Is.EqualTo(expectedSentence1));
    }

    /// <summary>
    /// Tests that we support multiple moods (and therefore multiple TreasureSentences) within one text sentence.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationSingleSentenceMultiMood()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/SingleSentenceMultiMood_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.GetCurrentPage().Count, Is.EqualTo(2));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Happy, "She's so");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Enthusiastic, "pretty!");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
    }

    /// <summary>
    /// Tests that the a single mood annotated text with multiple sentences produces the expected Contents array.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationSingleMoodHappyPath()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/SingleMoodMultiSentence_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(3));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Enthusiastic, "She's so pretty!");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Enthusiastic, "Here we sit.");
        TreasureSentence expectedSentence3 = new TreasureSentence(Mood.Enthusiastic, "There we stand?");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(expectedSentence3));
    }

    /// <summary>
    /// Tests that a well-formed mood annotated text produces the expected Contents array.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationHappyPath()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/LillyLittlebush_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(7));
        TreasureSentence case1_expectedSentence1 = new TreasureSentence(Mood.Enthusiastic, "She's so pretty!");
        TreasureSentence case1_expectedSentence2 = new TreasureSentence(Mood.Enthusiastic, "And leafy!");
        TreasureSentence case1_expectedSentence3 = new TreasureSentence(Mood.Sultry, "Her name's Lily Littlebush.");
        TreasureSentence case1_expectedSentence4 = new TreasureSentence(Mood.Sultry, "She's leafy!");
        TreasureSentence case1_expectedSentence5 = new TreasureSentence(Mood.Sultry, "Are you?!");
        TreasureSentence case1_expectedSentence6 = new TreasureSentence(Mood.Happy, "Let's take a look at her story:");
        TreasureSentence case1_expectedSentence7 = new TreasureSentence(Mood.Happy, "she sits in the center of the garden, keeping good and gentle watch, patting puppies as they play.");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(case1_expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(case1_expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(case1_expectedSentence3));
        Assert.That(systemUnderText.Pages[0][3], Is.EqualTo(case1_expectedSentence4));
        Assert.That(systemUnderText.Pages[0][4], Is.EqualTo(case1_expectedSentence5));
        Assert.That(systemUnderText.Pages[0][5], Is.EqualTo(case1_expectedSentence6));
        Assert.That(systemUnderText.Pages[0][6], Is.EqualTo(case1_expectedSentence7));

        testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/HumongousFungus_TestDesc.txt").text;
        systemUnderText = new TreasureText();
        TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(10));
        TreasureSentence case2_expectedSentence1 = new TreasureSentence(Mood.Enthusiastic, "Look at the size of 'im!");
        TreasureSentence case2_expectedSentence2 = new TreasureSentence(Mood.Enthusiastic, "Crikey.");
        TreasureSentence case2_expectedSentence3 = new TreasureSentence(Mood.Sad, "If only there were more of him.");
        TreasureSentence case2_expectedSentence4 = new TreasureSentence(Mood.Curious, "Such a beauty.");
        TreasureSentence case2_expectedSentence5 = new TreasureSentence(Mood.Curious, "Mighty and magnificent;");
        TreasureSentence case2_expectedSentence6 = new TreasureSentence(Mood.Curious, "ancient beyond all comprehension, he is.");
        TreasureSentence case2_expectedSentence7 = new TreasureSentence(Mood.Serious, "Danger danger, for sure.");
        TreasureSentence case2_expectedSentence8 = new TreasureSentence(Mood.Happy, "Let's take a look at how he works...");
        TreasureSentence case2_expectedSentence9 = new TreasureSentence(Mood.Happy, "Fruiting bodies, now made from literal human bodies, spread throughout civilizations just like they used to spread through soil before the Spellplague…");
        TreasureSentence case2_expectedSentence10 = new TreasureSentence(Mood.Happy, "it's not ideal, but it sure is interesting!");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(case2_expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(case2_expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(case2_expectedSentence3));
        Assert.That(systemUnderText.Pages[0][3], Is.EqualTo(case2_expectedSentence4));
        Assert.That(systemUnderText.Pages[0][4], Is.EqualTo(case2_expectedSentence5));
        Assert.That(systemUnderText.Pages[0][5], Is.EqualTo(case2_expectedSentence6));
        Assert.That(systemUnderText.Pages[0][6], Is.EqualTo(case2_expectedSentence7));
        Assert.That(systemUnderText.Pages[0][7], Is.EqualTo(case2_expectedSentence8));
        Assert.That(systemUnderText.Pages[0][8], Is.EqualTo(case2_expectedSentence9));
        Assert.That(systemUnderText.Pages[0][9], Is.EqualTo(case2_expectedSentence10));
    }

    /// <summary>
    /// Tests that well-formed annotated text over multiple lines works as expected.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationMultiline()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/Multiline_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(4));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Curious, "Wow, what's bubbling away in that beaker?");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Sultry, "Looks spicy!");
        TreasureSentence expectedSentence3 = new TreasureSentence(Mood.Serious, "Oook ook!");
        TreasureSentence expectedSentence4 = new TreasureSentence(Mood.Serious, "Lemme see.");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(expectedSentence3));
        Assert.That(systemUnderText.Pages[0][3], Is.EqualTo(expectedSentence4));
    }


    /// <summary>
    /// Tests that text with no mood annotations produces a Contents in the correct sequence and with each element associated with Mood.Neutral.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationNoAnnotationsError()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/NoAnnotationsError_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(3));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Neutral, "She's so pretty!");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Neutral, "Ooh look a horse.");
        TreasureSentence expectedSentence3 = new TreasureSentence(Mood.Neutral, "Hmm, indeed indeed?");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(expectedSentence3));
    }

    /// <summary>
    /// Tests that text containing an unclosed opener mood annotation token throws the expected Exception.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationUnmatchedOpenersError()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/UnmatchedOpenerError_TestDesc.txt").text;
        Assert.That(
            () => TreasureText.ParseAnnotatedText(testText), Throws.TypeOf<ArgumentException>()
            .With
            .Message
            .Contains("Unmatched mood annotation opener detected at index 16"));

    }

    /// <summary>
    /// Tests that text with a parsing token interrupting the mood token pairing throws as expected.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationInterruptedError()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/InterruptedMoodError_TestDesc.txt").text;
        Assert.Throws<System.ArgumentException>(() => TreasureText.ParseAnnotatedText(testText));
    }

    /// <summary>
    /// Tests that multiple mood annotations contiguously are well-handled, with the last being set as the current mood.
    /// </summary>
    [Test]
    public void ParseMoodAnnotationMultipleContiguousMoodsError()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/MultiMoodError_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(3));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Happy, "She's so pretty!");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Curious, "Ooh look a horse.");
        TreasureSentence expectedSentence3 = new TreasureSentence(Mood.Curious, "Who has hooves?");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(expectedSentence3));
    }

    /// <summary>
    /// Tests that pagination tokens produce the correct page layout.
    /// </summary>
    [Test]
    public void ParsePagination()
    {
        string testText = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Tests/Test_Assets/Resources/HumongousFungus_Pages_TestDesc.txt").text;
        TreasureText systemUnderText = TreasureText.ParseAnnotatedText(testText);
        Assert.That(systemUnderText.Pages.Count, Is.EqualTo(4));
        Assert.That(systemUnderText.Pages[0].Count, Is.EqualTo(8));
        Assert.That(systemUnderText.Pages[1].Count, Is.EqualTo(2));
        Assert.That(systemUnderText.Pages[2].Count, Is.EqualTo(1));
        Assert.That(systemUnderText.Pages[3].Count, Is.EqualTo(1));
        TreasureSentence expectedSentence1 = new TreasureSentence(Mood.Enthusiastic, "Look at the size of 'im!");
        TreasureSentence expectedSentence2 = new TreasureSentence(Mood.Enthusiastic, "Crikey.");
        TreasureSentence expectedSentence3 = new TreasureSentence(Mood.Sad, "If only there were more of him.");
        TreasureSentence expectedSentence4 = new TreasureSentence(Mood.Curious, "Such a beauty.");
        TreasureSentence expectedSentence5 = new TreasureSentence(Mood.Curious, "Mighty and magnificent;");
        TreasureSentence expectedSentence6 = new TreasureSentence(Mood.Curious, "ancient beyond all comprehension, he is.");
        TreasureSentence expectedSentence7 = new TreasureSentence(Mood.Serious, "Danger danger, for sure.");
        TreasureSentence expectedSentence8 = new TreasureSentence(Mood.Happy, "Let's take a");
        TreasureSentence expectedSentence9 = new TreasureSentence(Mood.Happy, "look at how he works...");
        TreasureSentence expectedSentence10 = new TreasureSentence(Mood.Happy, "Fruiting bodies, now made from literal human bodies, spread");
        TreasureSentence expectedSentence11 = new TreasureSentence(Mood.Happy, "throughout civilizations just like they used to spread through soil before the Spellplague…");
        TreasureSentence expectedSentence12 = new TreasureSentence(Mood.Curious, "it's not ideal, but it sure is interesting!");
        Assert.That(systemUnderText.Pages[0][0], Is.EqualTo(expectedSentence1));
        Assert.That(systemUnderText.Pages[0][1], Is.EqualTo(expectedSentence2));
        Assert.That(systemUnderText.Pages[0][2], Is.EqualTo(expectedSentence3));
        Assert.That(systemUnderText.Pages[0][3], Is.EqualTo(expectedSentence4));
        Assert.That(systemUnderText.Pages[0][4], Is.EqualTo(expectedSentence5));
        Assert.That(systemUnderText.Pages[0][5], Is.EqualTo(expectedSentence6));
        Assert.That(systemUnderText.Pages[0][6], Is.EqualTo(expectedSentence7));
        Assert.That(systemUnderText.Pages[0][7], Is.EqualTo(expectedSentence8));
        Assert.That(systemUnderText.Pages[1][0], Is.EqualTo(expectedSentence9));
        Assert.That(systemUnderText.Pages[1][1], Is.EqualTo(expectedSentence10));
        Assert.That(systemUnderText.Pages[2][0], Is.EqualTo(expectedSentence11));
        Assert.That(systemUnderText.Pages[3][0], Is.EqualTo(expectedSentence12));
    }
}
