using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace FacilityMagazine
{
    public class Article
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; } 
        public string Annotation { get; set; }
        public string FilePath { get; set; }

        public override string ToString()
        {
            return $"Title: {Title}\nAuthor: {Author}\nAnnotation: {Annotation}\n";
        }
    }

    public class SearchCriteria
    {
        public string Author { get; set; }
        public string Keyword { get; set; } // Шукатимемо в анотації або назві
    }


    public interface IXmlSearchStrategy
    {
        List<Article> Search(string filePath, SearchCriteria criteria);
    }

    public class DomSearchStrategy : IXmlSearchStrategy
    {
        public List<Article> Search(string filePath, SearchCriteria criteria)
        {
            var results = new List<Article>();
            var doc = new XmlDocument();
            doc.Load(filePath);

            var nodes = doc.SelectNodes("//Article");
            foreach (XmlNode node in nodes)
            {
                var article = ParseNode(node);
                if (IsMatch(article, criteria))
                {
                    results.Add(article);
                }
            }
            return results;
        }

        private Article ParseNode(XmlNode node)
        {
            return new Article
            {
                Title = node.Attributes["Title"]?.Value ?? "",
                Author = node.Attributes["Author"]?.Value ?? "",
                Category = node.Attributes["Category"]?.Value,
                Annotation = node.SelectSingleNode("Annotation")?.InnerText ?? "",
                FilePath = node.SelectSingleNode("FilePath")?.InnerText ?? ""
            };
        }

        private bool IsMatch(Article article, SearchCriteria criteria)
        {
            bool authorMatch = string.IsNullOrEmpty(criteria.Author) || article.Author == criteria.Author;
            bool keywordMatch = string.IsNullOrEmpty(criteria.Keyword) ||
                                article.Annotation.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase) ||
                                article.Title.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase);

            return authorMatch && keywordMatch;
        }
    }

    public class SaxSearchStrategy : IXmlSearchStrategy
    {
        public List<Article> Search(string filePath, SearchCriteria criteria)
        {
            var results = new List<Article>();
            using (XmlReader reader = XmlReader.Create(filePath))
            {
                Article currentArticle = null;

                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Article")
                    {
                        currentArticle = new Article();
                        currentArticle.Title = reader.GetAttribute("Title");
                        currentArticle.Author = reader.GetAttribute("Author");
                        currentArticle.Category = reader.GetAttribute("Category");
                    }
                    else if (reader.NodeType == XmlNodeType.Element && currentArticle != null)
                    {
                        if (reader.Name == "Annotation")
                        {
                            currentArticle.Annotation = reader.ReadElementContentAsString();
                        }
                        else if (reader.Name == "FilePath")
                        {
                            currentArticle.FilePath = reader.ReadElementContentAsString();
                        }
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "Article")
                    {
                        if (currentArticle != null && IsMatch(currentArticle, criteria))
                        {
                            results.Add(currentArticle);
                        }
                        currentArticle = null;
                    }
                }
            }
            return results;
        }

        private bool IsMatch(Article article, SearchCriteria criteria)
        {
            bool authorMatch = string.IsNullOrEmpty(criteria.Author) || article.Author == criteria.Author;
            bool keywordMatch = string.IsNullOrEmpty(criteria.Keyword) ||
                                article.Annotation.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase) ||
                                article.Title.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase);
            return authorMatch && keywordMatch;
        }
    }

    public class LinqSearchStrategy : IXmlSearchStrategy
    {
        public List<Article> Search(string filePath, SearchCriteria criteria)
        {
            var doc = XDocument.Load(filePath);

            var query = from item in doc.Descendants("Article")
                        let article = new Article
                        {
                            Title = (string)item.Attribute("Title"),
                            Author = (string)item.Attribute("Author"),
                            Category = (string)item.Attribute("Category"),
                            Annotation = (string)item.Element("Annotation"),
                            FilePath = (string)item.Element("FilePath")
                        }
                        where (string.IsNullOrEmpty(criteria.Author) || article.Author == criteria.Author) &&
                              (string.IsNullOrEmpty(criteria.Keyword) ||
                               article.Annotation.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase) ||
                               article.Title.Contains(criteria.Keyword, StringComparison.OrdinalIgnoreCase))
                        select article;

            return query.ToList();
        }
    }
}
