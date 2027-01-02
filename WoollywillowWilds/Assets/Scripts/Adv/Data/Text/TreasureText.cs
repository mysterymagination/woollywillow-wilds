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
        /// <summary>
        /// Smart enum with data describing the parser tokens.
        /// </summary>
        public sealed class AnnotationTokenReference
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

            private AnnotationTokenReference(string stringRepresentation, string pattern)
            {
                MatchString = stringRepresentation;
                MatchPattern = pattern;
            }
        }
        /// <summary>
        /// Tracker for a particular token found in particular text, containing the <see cref="AnnotationTokenReference"/> that
        /// defines the parameters of the token as well as the <see cref="Match"/> containing the details of where/how it was found
        /// in the current text.
        /// </summary>
        public class AnnotationToken
        {
            public AnnotationTokenReference TokenReference { get; }
            public Match Match { get; set; }

            public AnnotationToken(AnnotationTokenReference tokenReference)
            {
                TokenReference = tokenReference;
            }
            public AnnotationToken(AnnotationTokenReference tokenReference, Match match)
            {
                TokenReference = tokenReference;
                Match = match;
            }
        }

        /// An ordered array of TreasureSentence arrays, each page holds text associated with relevant Mood that should be rendered
        /// together; subsequent pages will display after the UI prompts for user input.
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
            /// tracks the parser's current position in the raw text corpus.
            int currentTextPosition = 0;

            // todo: I think I would prefer doing relative accounting rather than absolute; the abs approach is breaking my brain.
            int totalTextProcessed = 0;
            int totalText = annotatedText.Length;
            //while (totalTextProcessed < totalText)
            //{
            // todo: figure out where everything is from our current vantage; page breaks are supported everywhere, so if the next matched thing
            //  is a page break, proceed to a new page. Otherwise, follow the below algo for establishing annotation blocks and sentences within them.
            int chunkTextProcessed = 0;

            MatchCollection annotationOpeners = Regex.Matches(annotatedText, AnnotationTokenReference.Opener.MatchPattern);
            MatchCollection annotationClosers = Regex.Matches(annotatedText, AnnotationTokenReference.Closer.MatchPattern);
            MatchCollection pageBreaks = Regex.Matches(annotatedText, AnnotationTokenReference.Pagination.MatchPattern);
            MatchCollection fullStops = Regex.Matches(annotatedText, AnnotationTokenReference.Fullstop.MatchPattern);

            // todo: need to support cases where we have multiple instances of any given categorical token before another,
            //  e.g. multiple mood annotations and/or fullstops before the first page break. We could simply treat
            //  page breaks as special tokens and divide the text up into pages ahead of time, but I was really hoping to
            //  treat all token equally to make the algorithm more extensible and flexible.
            //  One approach that might allow for that without weird mid-loop updates and stuff would be to match against all
            //  tokens in the corpus up front rather than sampling one of each category, and sequencing the array of matched tokens
            //  by their order of appearance in the text.

            // todo: LINQ transform magic to take a list of Matches in a MatchCollection and create a list of
            // AnnotationToken wrappers around each Match object.
            List<AnnotationToken> unorderedTokens = annotationOpeners.ToList().Select(match => new AnnotationToken(AnnotationTokenReference.Opener, match)).ToList();
            unorderedTokens.AddRange(annotationClosers.ToList().Select(match => new AnnotationToken(AnnotationTokenReference.Closer, match)).ToList());
            unorderedTokens.AddRange(pageBreaks.ToList().Select(match => new AnnotationToken(AnnotationTokenReference.Pagination, match)).ToList());
            unorderedTokens.AddRange(fullStops.ToList().Select(match => new AnnotationToken(AnnotationTokenReference.Fullstop, match)).ToList());

            Debug.Log("Unordered token match list says: " + string.Join(", ", unorderedTokens));
            List<AnnotationToken> orderedTokens = unorderedTokens.OrderBy(token => token.Match.Index).ToList();
            Debug.Log("Ordered token match list says: " + string.Join(", ", orderedTokens));

            /// tracks the position in the text corpus of the current renderable content text.
            int currentContentPosition = 0;
            int paginationPosition = 0;
            for (int tokenIdx = 0; tokenIdx < orderedTokens.Count; tokenIdx++)
            {
                AnnotationToken token = orderedTokens[tokenIdx];
                Debug.Log("Token at " + tokenIdx + " represents " + orderedTokens[tokenIdx]);
                switch (token.TokenReference)
                {
                    case AnnotationTokenReference.Opener:
                        chunkTextProcessed += AnnotationTokenReference.Opener.MatchString.Length;
                        Debug.Log("Annotation opener read at " + token.Match.Index + " offset from current text position " + currentTextPosition + ", adding " + AnnotationTokenReference.Opener.MatchString.Length + " to chunk text processed count " + chunkTextProcessed);
                        // sanity check that the next token is a mood annotation closer
                        if (orderedTokens.Count() <= tokenIdx + 1 || orderedTokens[tokenIdx + 1].TokenReference != AnnotationTokenReference.Closer)
                        {
                            throw new ArgumentException("Unmatched mood annotation opener detected at index " + token.Match.Index + " of the input string: `" + annotatedText + "`");
                        }
                        break;
                    case AnnotationTokenReference.Closer:
                        AnnotationToken openerToken = orderedTokens[tokenIdx - 1];
                        if (openerToken.TokenReference == AnnotationTokenReference.Opener)
                        {
                            openerPosition = openerToken.Match.Index;
                            closerPosition = token.Match.Index;
                            currentContentPosition = closerPosition + AnnotationTokenReference.Closer.MatchString.Length;
                            int moodTextPosition = openerPosition + AnnotationTokenReference.Opener.MatchString.Length;
                            // mood text begins past the opener token and goes for however many characters we see between that position and the beginning of the closer token.
                            string moodString = annotatedText.Substring(currentTextPosition + moodTextPosition, closerPosition - moodTextPosition);
                            currentMood = StringToMood(moodString);
                            chunkTextProcessed += moodString.Length + AnnotationTokenReference.Closer.MatchString.Length;
                            Debug.Log(
                                "Current mood read at annotation closer as " + currentMood + ", annotation closer read at " + closerPosition
                                + " offset from current text position " + currentTextPosition + ", adding mood string len " + moodString.Length + " + closer len "
                                + AnnotationTokenReference.Closer.MatchString.Length + " to chunk text processed count " + chunkTextProcessed
                            );
                        }
                        else
                        {
                            throw new ArgumentException("Closer token at "+token.Match.Index+" was not immediately preceded by an opener.");
                        }
                        break;
                    case AnnotationTokenReference.Pagination:
                        treasureText.TurnPage();
                        paginationPosition = token.Match.Index;
                        string contentFragment = annotatedText.Substring(
                            currentTextPosition + chunkTextProcessed,
                            paginationPosition - currentContentPosition
                        );
                        TreasureSentence sentence = new TreasureSentence(currentMood, contentFragment);
                        treasureText.AddSentence(sentence);
                        chunkTextProcessed += contentFragment.Length;
                        chunkTextProcessed += paginationToken.Length;
                        Debug.Log("Adding `" + sentence.ToString() + "` at page break `" + token + "`");
                        break;
                    case AnnotationTokenReference.Fullstop:
                        chunkTextProcessed += token.Match.Value.Length;
                        int contentLength = token.Match.Index - currentContentPosition;
                        string content = annotatedText.Substring(currentTextPosition + chunkTextProcessed, contentLength + token.Match.Value.Length);
                        TreasureSentence sentence = new TreasureSentence(currentMood, content);
                        treasureText.AddSentence(sentence);
                        chunkTextProcessed += content.Length;
                        Debug.Log("Adding `" + sentence.ToString() + "` at fullstop `" + token + "`");
                        // look for whitespace between fullstop and next non-whitespace character, count 'em, and add to text processed.
                        string nonWhitespacePattern = @"(\S)|(\n\n)+";
                        Match nextNonWS = Regex.Match(annotatedText.Substring(currentTextPosition + chunkTextProcessed), nonWhitespacePattern);
                        if (nextNonWS.Success)
                        {
                            int spacerCount = nextNonWS.Index - currentTextPosition + chunkTextProcessed
                            chunkTextProcessed += spacerCount;
                        }
                        else
                        {
                            if (currentTextPosition + chunkTextProcessed + 1 != annotatedText.Length)
                            {
                                throw new ArgumentException("We found no further non-WS characters after the final fullstop token`"+token+"`, but we still have dangling text: `"+annotatedText.Substring(currentTextPosition+chunkTextProcessed)+"`");
                            }
                        }
                        break;
                }

                currentTextPosition += chunkTextProcessed;
            }

            // at this point we should be at the end of the trimmed annotatedText; throw error if not.
            if (currentTextPosition + 1 != annotatedText.Length)
            {
                throw new ArgumentException("We finished processing the annotation tokens, including fullstop patterns, but we still have dangling text: `"+annotatedText.Substring(currentTextPosition)+"`");
            }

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
