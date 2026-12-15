/**
 * Copyright 2023 Y. Meyer-Norwood
 * Copyright 2020 Dan Tulloh
 * Copyright 2016 Carsten Gehling
 *
 * For a full list of contributing authors, see:
 *
 *     https://jirastopwatch.com/contributors
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at:
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

namespace StopWatchTest
{
    using NUnit.Framework;
    using StopWatch;


    [TestFixture]
    public class JiraKeyHelpersTest
    {
        [Test]
        public void ParseUrlToKey_ReturnsKeyOnFirstMatch()
        {
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"KEY-123"), Is.EqualTo("KEY-123"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/browse/KEY-123"), Is.EqualTo("KEY-123"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"browse/KEY-123"), Is.EqualTo("KEY-123"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/browse/KEY-123?foo=bar&key=FOO-555"), Is.EqualTo("KEY-123"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/browse/KEY-123/somefoo/qwe?foo=bar&key=FOO-555"), Is.EqualTo("KEY-123"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/bwse/KEY-123"), Is.EqualTo("KEY-123"));
        }

        [Test]
        public void ParseUrlToKey_ReturnsOriginalTextOnNoMatch()
        {
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"ABC"), Is.EqualTo("ABC"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/bwse/"), Is.EqualTo("http://jira.test.local/bwse/"));
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"http://jira.test.local/browse/KEY-"), Is.EqualTo("http://jira.test.local/browse/KEY-"));
        }

        [Test]
        public void ParseUrlToKey_PrefersTheKeyAfterBrowse()
        {
            Assert.That(JiraKeyHelpers.ParseUrlToKey(@"https://jira-2.empresa.com/browse/ABC-123"), Is.EqualTo("ABC-123"));
        }

        [TestCase(CopyFormat.IssueKey, "https://jira.test.local", "KEY-123")]
        [TestCase(CopyFormat.IssueUrl, "https://jira.test.local", "https://jira.test.local/browse/KEY-123")]
        [TestCase(CopyFormat.IssueUrl, "https://jira.test.local/", "https://jira.test.local/browse/KEY-123")]
        [TestCase(CopyFormat.IssueUrl, "", "KEY-123")]
        public void TextToCopy_FollowsTheFormat(CopyFormat format, string jiraBaseUrl, string expected)
        {
            Assert.That(JiraKeyHelpers.TextToCopy(format, jiraBaseUrl, "KEY-123"), Is.EqualTo(expected));
        }

        [TestCase(CopyFormat.IssueKey, CopyFormat.IssueUrl)]
        [TestCase(CopyFormat.IssueUrl, CopyFormat.IssueKey)]
        public void OtherFormat_ReturnsTheOpposite(CopyFormat format, CopyFormat expected)
        {
            Assert.That(JiraKeyHelpers.OtherFormat(format), Is.EqualTo(expected));
        }

        [TestCase(CopyFormat.IssueKey, "https://jira.test.local", "Copy parent issue key\nShift+click: copy URL")]
        [TestCase(CopyFormat.IssueUrl, "https://jira.test.local", "Copy parent issue URL\nShift+click: copy key")]
        [TestCase(CopyFormat.IssueUrl, "", "Copy parent issue key")]
        public void CopyToolTip_SaysWhatEachClickCopies(CopyFormat format, string jiraBaseUrl, string expected)
        {
            Assert.That(JiraKeyHelpers.CopyToolTip(format, jiraBaseUrl, "parent issue"), Is.EqualTo(expected));
        }
    }
}
