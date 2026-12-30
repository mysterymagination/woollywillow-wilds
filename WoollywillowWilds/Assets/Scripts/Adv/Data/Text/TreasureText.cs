using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace WildsAdv
{
    public enum Mood
    {
        Happy,
        Enthusiastic,
        Angry,
        Sad,
        Sultry,
        Serious,
        Curious,
        Neutral
    }

    /// <summary>
    /// A sentence containing associated mood and text. The property setters are private because we overload Equals() and therefore GetHashCode(), and the hashcode is computed
    /// based on the property values; it can be dangerous to have runtime-mutable values used to derive a hashcode since that could lead to the hashcode changing while the
    /// object is stored in a hashtable in-memory.
    /// </summary>
    [Serializable]
    public class TreasureSentence
    {
        public enum AnnotationTokens
        {
            OPENER,
            CLOSER,
            FULLSTOP,
            PAGINATION
        }
        public sealed class AnnotationToken
        {
            public const string STRING_OPENER = "[@";
            public const string STRING_CLOSER = "@]";
            public const string STRING_PAGINATION = "\n\n";
            public const string PATTERN_OPENER = @"(\[@)+";
            public const string PATTERN_CLOSER = @"(@\])+";
            public const string PATTERN_FULLSTOP = "[.!?:;…]+";
            public const string PATTERN_MOOD_ANNOTATION_PAIR = @"(\[@|@\])+";
            // double newline, one to newline down from the end of
            // the last text line and one to skip a line, indicates
            // a 'page' break where the renderer should pause for user
            // input indicating progress should resume.
            public const string PATTERN_PAGINATION = "(\n\n)+";
            public static readonly AnnotationToken Opener = new(STRING_OPENER, PATTERN_OPENER);
            public static readonly AnnotationToken Closer = new(STRING_CLOSER, PATTERN_CLOSER);
            public static readonly AnnotationToken Fullstop = new(null, PATTERN_FULLSTOP);
            public static readonly AnnotationToken Pagination = new(STRING_PAGINATION, PATTERN_PAGINATION);

            public string MatchString { get; }
            public string MatchPattern { get; }
            public Match Match { get; set; }

            private AnnotationToken(string stringRepresentation, string pattern)
            {
                MatchString = stringRepresentation;
                MatchPattern = pattern;
            }
        }
        public TreasureSentence(Mood mood, string text)
        {
            SentenceText = text;
            SentenceMood = mood;
        }
        [field: SerializeField]
        public string SentenceText { get; private set; }
        [field: SerializeField]
        public Mood SentenceMood { get; private set; } = Mood.Neutral;

        override public string ToString()
        {
            return "{\n  \"text\": \"" + SentenceText + "\",\n  \"mood\": \"" + SentenceMood + "\"\n}";
        }

        public override bool Equals(object obj)
        {
            TreasureSentence otherSentence = (TreasureSentence)obj;
            return otherSentence.SentenceMood == this.SentenceMood
            && otherSentence.SentenceText.Equals(this.SentenceText);
        }
        public override int GetHashCode()
        {
            return JsonUtility.ToJson(this).GetHashCode();
        }
    }
    /// <summary>
    /// A text string in which each sentence can be associated with a mood; these will help inform
    /// which voice sfx track/segment should play for that sentence.
    /// </summary>
    [Serializable]
    public class TreasureText
    {
        /**
         * An ordered array of TreasureSentence arrays, each page holds text associated with relevant Mood that should be rendered
         * together; subsequent pages will display after the UI prompts for user input.
         */
        public List<List<TreasureSentence>> Pages { get; set; } = new List<List<TreasureSentence>>();
        public int CurrentPage { get; set; } = 0;

        /// <summary>
        /// Fetches the <see cref="TreasureSentence"/> list whose contents represent the current page to render.
        /// </summary>
        /// <returns>Contents of the current page.</returns>
        public List<TreasureSentence> GetCurrentPage()
        {
            return Pages[CurrentPage];
        }

        /// <summary>
        /// Adds a new page to Pages and increments CurrentPage.
        /// </summary>
        public void TurnPage()
        {
            Pages.Add(new List<TreasureSentence>());
            CurrentPage += 1;
        }

        /// <summary>
        /// Adds the input sentence to the current page.
        /// </summary>
        /// <param name="sentence">A <see cref="TreasureSentence"/> to be added to the current page.</param>
        public void AddSentence(TreasureSentence sentence)
        {
            GetCurrentPage().Add(sentence);
        }

        /// <summary>
        /// Extracts the text from the list of <see cref="TreasureSentence"/>s on the current page.
        /// </summary>
        /// <returns>Contents of the current page.</returns>
        public string ReadCurrentPage()
        {
            var page = GetCurrentPage();
            var sb = new StringBuilder();
            foreach (var sentence in page)
            {
                sb.Append(sentence);
                sb.Append(" ");
            }
            sb.Remove(sb.Length - 1, 1);
            return sb.ToString();
        }

        public static Mood StringToMood(string moodString)
        {
            if (moodString.Equals(Mood.Happy.ToString().ToLower()))
            {
                return Mood.Happy;
            }
            else if (moodString.Equals(Mood.Enthusiastic.ToString().ToLower()))
            {
                return Mood.Enthusiastic;
            }
            else if (moodString.Equals(Mood.Angry.ToString().ToLower()))
            {
                return Mood.Angry;
            }
            else if (moodString.Equals(Mood.Neutral.ToString().ToLower()))
            {
                return Mood.Neutral;
            }
            else if (moodString.Equals(Mood.Sad.ToString().ToLower()))
            {
                return Mood.Sad;
            }
            else if (moodString.Equals(Mood.Serious.ToString().ToLower()))
            {
                return Mood.Serious;
            }
            else if (moodString.Equals(Mood.Sultry.ToString().ToLower()))
            {
                return Mood.Sultry;
            }
            else if (moodString.Equals(Mood.Curious.ToString().ToLower()))
            {
                return Mood.Curious;
            }
            else
            {
                Debug.LogWarning("Input string " + moodString + " does not match any known moods. Happy by default!");
                return Mood.Happy;
            }
        }

        /// <summary>
        /// Builds a <see cref="TreasureText" /> instance by parsing the given mood-annotated string.
        /// The new <see cref="TreasureText" />'s Pages array will be populated with sentence(s) and
        /// associated mood in the required sequence to have the complete text passage make sense.
        /// todo: support multi-mooded sentences?
        /// </summary>
        /// <param name="rawAnnotatedText">A text string annotated with mood e.g. [@happy@]</param>
        /// <returns>A 2D List of <see cref="TreasureSentence" />s with first level array
        /// representing virtual pages of text and the second level holding an array of sentences,
        /// each associated with a mood.</returns>
        public static TreasureText ParseAnnotatedText(string rawAnnotatedText)
        {
            TreasureText treasureText = new TreasureText();
            treasureText.Pages.Add(new List<TreasureSentence>());

            // remove leading and trailing whitespace from the equation.
            string annotatedText = rawAnnotatedText.Trim();
            Mood currentMood = Mood.Neutral;
            int currentTextPosition = 0;
            //int nextAnnotationPosition;
            const string annotationTokenOpener = "[@";
            const string annotationTokenCloser = "@]";
            const string paginationToken = "\n\n";
            string annotationTokenOpenerPattern = @"(\[@)+";
            string annotationTokenCloserPattern = @"(@\])+";
            string fullstopPattern = "[.!?:;…]+";
            string annotationTokensPattern = @"(\[@|@\])+"; // or me lookin' at this code XD
            // double newline, one to newline down from the end of
            // the last text line and one to skip a line, indicates
            // a 'page' break where the renderer should pause for user
            // input indicating progress should resume.
            string paginationPattern = "(\n\n)+";
            // todo: do we want to support page breaks within a given annotated set of sentences? If so, then we'll need to search for
            //  pagination pattern inside the annotation processing loop. Else, we can split on pagination up here and then use the
            //  annotation parsing mostly unmodified.
            string[] textPages = Regex.Split(annotatedText, paginationPattern);

            // todo: I think I would prefer doing relative accounting rather than absolute; the abs approach is breaking my brain.
            int totalTextProcessed = 0;
            int totalText = annotatedText.Length;
            //while (totalTextProcessed < totalText)
            //{
            // todo: figure out where everything is from our current vantage; page breaks are supported everywhere, so if the next matched thing
            //  is a page break, proceed to a new page. Otherwise, follow the below algo for establishing annotation blocks and sentences within them.
            int chunkTextProcessed = 0;

            MatchCollection annotationOpeners = Regex.Matches(annotatedText, annotationTokenOpenerPattern);
            MatchCollection annotationClosers = Regex.Matches(annotatedText, annotationTokenCloserPattern);
            MatchCollection pageBreaks = Regex.Matches(annotatedText, paginationPattern);
            MatchCollection fullStops = Regex.Matches(annotatedText, fullstopPattern);

            // todo: need to support cases where we have multiple instances of any given categorical token before another,
            //  e.g. multiple mood annotations and/or fullstops before the first page break. We could simply treat
            //  page breaks as special tokens and divide the text up into pages ahead of time, but I was really hoping to
            //  treat all token equally to make the algorithm more extensible and flexible.
            //  One approach that might allow for that without weird mid-loop updates and stuff would be to match against all
            //  tokens in the corpus up front rather than sampling one of each category, and sequencing the array of matched tokens
            //  by their order of appearance in the text.

            // find the next token
            List<Match> unorderedTokenMatches = annotationOpeners.ToList();
            unorderedTokenMatches.AddRange(annotationClosers.ToList());
            unorderedTokenMatches.AddRange(pageBreaks.ToList());
            unorderedTokenMatches.AddRange(fullStops.ToList());
            Debug.Log("Unordered token match list says: " + string.Join(", ", unorderedTokenMatches));
            List<Match> orderedTokenMatches = unorderedTokenMatches.OrderBy(tokenMatches => tokenMatches.Index).ToList();
            Debug.Log("Ordered token match list says: " + string.Join(", ", orderedTokenMatches));

            int openerIndex = 0;
            int closerIndex = 0;
            int openerPosition = 0;
            int closerPosition = 0;
            int paginationPosition = 0;
            for (int tokenIdx = 0; tokenIdx < orderedTokenMatches.Count; tokenIdx++)
            {
                string token = orderedTokenMatches[tokenIdx].Value;
                Debug.Log("Token at " + tokenIdx + " represents " + orderedTokenMatches[tokenIdx].Value);
                switch (token)
                {
                    case annotationTokenOpener:
                        openerIndex = tokenIdx;
                        chunkTextProcessed += annotationTokenOpener.Length;
                        Debug.Log("Annotation opener read at " + orderedTokenMatches[openerIndex].Index + " offset from current text position " + currentTextPosition + ", adding " + annotationTokenOpener.Length + " to chunk text processed count " + chunkTextProcessed);
                        // sanity check that the next token is a mood annotation closer
                        if (orderedTokenMatches.Count() <= tokenIdx + 1 || !orderedTokenMatches[tokenIdx + 1].Value.Equals(annotationTokenCloser))
                        {
                            throw new Exception("Unmatched mood annotation opener detected at index " + orderedTokenMatches[openerIndex].Index + " of the input string: `" + annotatedText + "`");
                        }
                        break;
                    case annotationTokenCloser:
                        closerIndex = tokenIdx;
                        if (closerIndex - openerIndex == 1)
                        {
                            openerPosition = orderedTokenMatches[openerIndex].Index;
                            closerPosition = orderedTokenMatches[closerIndex].Index;
                            int textContentPosition = openerPosition + annotationTokenOpener.Length;
                            string moodString = annotatedText.Substring(currentTextPosition + textContentPosition, closerPosition - textContentPosition);
                            currentMood = StringToMood(moodString);
                            chunkTextProcessed += moodString.Length + annotationTokenCloser.Length;
                            Debug.Log("Current mood read at annotation closer as " + currentMood + ", annotation closer read at " + closerPosition + " offset from current text position " + currentTextPosition + ", adding mood string len " + moodString.Length + " + closer len " + annotationTokenCloser.Length + " to chunk text processed count " + chunkTextProcessed);
                        }
                        else
                        {
                            throw new ArgumentException("A mood annotation token was found interrupting an opening and closing token pair.");
                        }
                        break;
                    case paginationToken:
                        treasureText.TurnPage();
                        closerPosition = orderedTokenMatches[closerIndex].Index;
                        paginationPosition = orderedTokenMatches[tokenIdx].Index;
                        string contentFragment = annotatedText.Substring(
                            currentTextPosition + chunkTextProcessed,
                            paginationPosition - closerPosition
                        );
                        TreasureSentence sentence = new TreasureSentence(currentMood, contentFragment);
                        treasureText.AddSentence(sentence);
                        chunkTextProcessed += contentFragment.Length;
                        chunkTextProcessed += paginationToken.Length;
                        Debug.Log("Adding `" + sentence.ToString() + "` at page break `" + token + "`");
                        break;
                }
                // since fullstop represents multiple characters we need to match anew.
                Match fullStop = Regex.Match(token, fullstopPattern);
                if (fullStop.Success)
                {
                    chunkTextProcessed += token.Length;
                    string content = annotatedText.Substring(currentTextPosition + chunkTextProcessed, orderedTokenMatches[tokenIdx].Index + 1);
                    TreasureSentence sentence = new TreasureSentence(currentMood, content);
                    treasureText.AddSentence(sentence);
                    Debug.Log("Adding `" + sentence.ToString() + "` at fullstop `" + token + "`");
                }

                // todo: are we counting the non-pagination whitespace after a fullstop?
            }
            currentTextPosition += chunkTextProcessed;
            totalTextProcessed += chunkTextProcessed;

            // todo: FlexAlgo (flexible, extensible, symbolic rather than arithmetic, robust) process the ordered tokens:
            //  1. Pagination ends the current Page's last sentence at the pagination token
            //     and then appends a new page to the Pages list.
            //  2. Annotation opener changes current mood.
            //  3. Annotation closer marks the beginning of sentence content.
            //  4. Full stop marks the normal end of a sentence; if we're not at the end of
            //     the file contents, add a new sentence to the current mood set and start
            //     adding the next text content to it.
            //}
            return treasureText;

            /*
            while ((nextAnnotationPosition = annotatedText.IndexOf(annotationTokenOpener, currentTextPosition)) >= 0)
            {
                int textProcessed = 0;
                Match nextFullstop = Regex.Match(annotatedText.Substring(currentTextPosition), fullstopPattern);
                int absoluteMatchPosition = nextFullstop.Index + currentTextPosition;
                Match nextPage = Regex.Match(annotatedText.Substring(currentTextPosition), paginationPattern);
                int absoluteNextPage = nextPage.Index + currentTextPosition;
                Debug.Log("treasuretext parsing; Pagination match success: " + nextPage.Success);
                Debug.Log("treasuretext parsing; From current pos " + currentTextPosition + ", nextAnnotation occurs at " + nextAnnotationPosition + ", and nextfullstop " + nextFullstop + " occurs at " + absoluteMatchPosition + ". Next page breaks occurs at " + absoluteNextPage);

                if (absoluteMatchPosition < nextAnnotationPosition)
                {
                    // mood continuation case, append next sentence substring to current mood bucket.
                    int currentMoodTextSpan = nextAnnotationPosition - currentTextPosition;
                    string currentMoodSentences = annotatedText.Substring(currentTextPosition, currentMoodTextSpan);
                    Debug.Log("Mood continuation case; current mood sentences are: " + currentMoodSentences);
                    string[] currentMoodSentencesArray = Regex.Split(currentMoodSentences, fullstopPattern);
                    foreach (string sentence in currentMoodSentencesArray)
                    {
                        if (currentTextPosition >= absoluteNextPage)
                        {
                            treasurePages.Add(new List<TreasureSentence>());
                            // refresh pagination mark in case we have multiple page breaks in a single annotation span
                            nextPage = Regex.Match(annotatedText.Substring(currentTextPosition), paginationPattern);
                            absoluteNextPage = nextPage.Index + currentTextPosition;
                            Debug.Log("treasuretext parsing; Pagination match success: " + nextPage.Success);
                            Debug.Log("treasuretext parsing; From current pos " + currentTextPosition + ", nextAnnotation occurs at " + nextAnnotationPosition + ", and nextfullstop " + nextFullstop + " occurs at " + absoluteMatchPosition + ". Next page breaks occurs at " + absoluteNextPage);

                        }
                        Match nextFullstopInContinuation = Regex.Match(annotatedText.Substring(currentTextPosition + textProcessed, currentMoodTextSpan - textProcessed), fullstopPattern);
                        string reconstructedSentence = sentence.Trim() + nextFullstopInContinuation;
                        // Split will give us an empty string on the far side of the final real split element.
                        if (reconstructedSentence.Length > 0)
                        {
                            TreasureSentence treasureSentence = new TreasureSentence(currentMood, reconstructedSentence);
                            Debug.Log("Mood continuation case; adding treasuresentence " + treasureSentence.ToString());
                            treasurePages[treasurePages.Count - 1].Add(treasureSentence);
                            textProcessed += sentence.Length + nextFullstopInContinuation.Length;
                            Debug.Log("Mood continuation case; text processed this frame: " + textProcessed);

                            // update currentTextPosition
                            currentTextPosition += textProcessed;
                        }
                        else
                        {
                            Debug.Log("Mood continuation case; ignoring everything else split text \"" + reconstructedSentence + "\"");
                        }
                    }
                    // jump to opening of next annotation.
                    //currentTextPosition = nextAnnotationPosition;
                    //Debug.Log("Mood continuation case; jumped currentTextPosition to " + currentTextPosition);
                }
                else
                {
                    // new mood case; parse it out and reset currentMood.
                    int nextCloseTokenPosition = annotatedText.IndexOf(annotationTokenCloser, currentTextPosition);
                    int firstMoodCharacterPosition = nextAnnotationPosition + annotationTokenOpener.Length;
                    int moodTokenLength = nextCloseTokenPosition - firstMoodCharacterPosition;
                    string moodString = annotatedText.Substring(firstMoodCharacterPosition, moodTokenLength).ToLower();
                    currentMood = StringToMood(moodString);
                    Debug.Log("New mood case; current mood set to: " + currentMood);
                    textProcessed += annotationTokenOpener.Length + annotationTokenCloser.Length + moodString.Length;
                    Debug.Log("New mood case; text processed this frame: " + textProcessed);

                    // update currentTextPosition
                    currentTextPosition += textProcessed;
                    Math.Clamp(currentTextPosition, 0, annotatedText.Length - 1);
                    Debug.Log("Current text pos incremented by textProcessed (" + textProcessed + ") is: " + currentTextPosition);
                }
            }
            // catch the last set of current mood sentence(s), since above loop will exit once we run out of annotations and will therefore leave the last annotated substring.
            if (currentTextPosition < annotatedText.Length - 1)
            {
                string currentMoodSentences = annotatedText.Substring(currentTextPosition, annotatedText.Length - currentTextPosition);
                Debug.Log("currentMoodSentences in the sweep is: " + currentMoodSentences + ", and currenttextpos landed at " + currentTextPosition);
                string[] currentMoodSentencesArray = Regex.Split(currentMoodSentences, fullstopPattern);
                foreach (string sentence in currentMoodSentencesArray)
                {
                    Match nextFullstop = Regex.Match(annotatedText.Substring(currentTextPosition), fullstopPattern);
                    string reconstructedSentence = sentence.Trim() + nextFullstop;
                    // If there's a fullstop pattern at the end of the text, we get a bogus empty string
                    // as an extra array element.
                    if (reconstructedSentence.Length > 0)
                    {
                        Debug.Log("sweep sentence split over fullstop: " + reconstructedSentence);
                        Contents.Add(new TreasureSentence(currentMood, reconstructedSentence));
                    }
                    currentTextPosition += sentence.Length + nextFullstop.Length;
                }
            }
            */

            /*
            foreach (TreasureSentence sentence in Contents)
            {
                Debug.Log("Parsed treasure sentence: " + sentence.ToString());
            }
            */

            // parse a mood annotated string into the Contents array.
            /// Algo (brittle, rigid, to the point):
            /// 1. Assume current mood of neutral and current text position P that begins at 0.
            /// 2. Find next `[@` token position A.
            /// 3. If A != NPOS: working case
            ///     4. Find the next fullstop token position S after P.
            ///     5. If S < A: mood continuation case
            ///         a. Take the text from P..A and split it over fullstop characters.
            ///         b. Add each sentence array element to the current mood bucket.
            ///     6. Else:
            ///         a. Match the text between `[@` token and `]` token to a mood and set that as the current mood.
            ///     7. Loop 2
            /*
                e.g.
                "[@neutral]hello. I am fine. How are you? [@happy]The day, she is warm! I wonder if the chipmunks will return? Godsend it so! [@enthusiastic]whaaaaaat's good, bb? [@sultry]oooooh my~! That's what she said. That's what he said."

                would produce the Contents:
                [
                    {
                        text: "hello."
                        mood: Mood.Neutral
                    },
                    {
                        text: "I am fine."
                        mood: Mood.Neutral
                    },
                    {
                        text: "How are you?"
                        mood: Mood.Neutral
                    },
                    {
                        text: "The day, she is warm!"
                        mood: Mood.Happy
                    },
                    {
                        text: "I wonder if the chipmunks will return?"
                        mood: Mood.Happy
                    },
                    {
                        text: "Godsend it so!"
                        mood: Mood.Happy
                    },
                    {
                        text: "whaaaaaat's good, bb?"
                        mood: Mood.Enthusiastic
                    },
                    {
                        text: "oooooh my~!"
                        mood: Mood.Sultry
                    },
                    {
                        text: "That's what she said."
                        mood: Mood.Sultry
                    },
                    {
                        text: "That's what he said."
                        mood: Mood.Sultry
                    },
                ]
            */
        }

        /// <summary>
        /// Dumps the string content of each TreasureSentence in the TreasureText.Pages 2D array into a single string.
        /// </summary>
        /// <returns>string containing the full text from Pages.</returns>
        override public string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (List<TreasureSentence> page in Pages)
            {
                foreach (TreasureSentence sentence in page)
                {
                    sb.Append(sentence);
                    sb.Append(" ");
                }
            }
            sb.Remove(sb.Length - 1, 1);
            return sb.ToString();
        }
    }
}
