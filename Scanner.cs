using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compiler
{
    class Scanner
    {
        private string _input;
        private int _position;

        private readonly HashSet<string> _keywords = new()
        {
            "for", "while", "if", "else", "int", "float", "double", "char", "return", "void"
        };

        private readonly HashSet<char> _operators = new()
        {
            '+', '-', '*', '/', '=', '<', '>', '!'
        };

        private readonly HashSet<char> _specialChars = new()
        {
            ';', ',', '(', ')', '{', '}', '[', ']'
        };

        public Scanner(string input)
        {
            _input = input;
            _position = 0;
        }

        public List<string> GetTokens()
        {
            List<string> tokens = new List<string>();

            while (_position < _input.Length)
            {
                char current = _input[_position];

                if (char.IsWhiteSpace(current))
                {
                    if (current == '\n')
                        tokens.Add("NEWLINE(\\n)");
                    else
                        tokens.Add("WHITESPACE");
                    _position++;
                }
                else if (char.IsLetter(current))
                {
                    string word = ReadIdentifier();
                    if (_keywords.Contains(word))
                        tokens.Add("KEYWORD(" + word + ")");
                    else
                        tokens.Add("IDENTIFIER(" + word + ")");
                }
                else if (char.IsDigit(current))
                {
                    string number = ReadNumber();
                    tokens.Add("NUMBER(" + number + ")");
                }
                else if (current == '\'' && _position + 2 < _input.Length && _input[_position + 2] == '\'')
                {
                    string ch = _input.Substring(_position, 3);
                    tokens.Add("CHAR_CONSTANT(" + ch + ")");
                    _position += 3;
                }
                else if (current == '/' && PeekNext() == '/')
                {
                    string comment = ReadComment();
                    tokens.Add("COMMENT(" + comment + ")");
                }
                else if (_operators.Contains(current))
                {
                    string op = ReadOperator();
                    tokens.Add("OPERATOR(" + op + ")");
                }
                else if (_specialChars.Contains(current))
                {
                    tokens.Add("SPECIAL(" + current + ")");
                    _position++;
                }
                else
                {
                    tokens.Add("UNKNOWN(" + current + ")");
                    _position++;
                }
            }

            return tokens;
        }

        private char PeekNext()
        {
            return _position + 1 < _input.Length ? _input[_position + 1] : '\0';
        }

        private string ReadIdentifier()
        {
            int start = _position;
            while (_position < _input.Length && char.IsLetterOrDigit(_input[_position]))
                _position++;
            return _input.Substring(start, _position - start);
        }

        private string ReadNumber()
        {
            int start = _position;
            while (_position < _input.Length && (char.IsDigit(_input[_position]) || _input[_position] == '.'))
                _position++;
            return _input.Substring(start, _position - start);
        }

        private string ReadComment()
        {
            int start = _position;
            while (_position < _input.Length && _input[_position] != '\n')
                _position++;
            return _input.Substring(start, _position - start);
        }

        private string ReadOperator()
        {
            int start = _position;
            if (_position + 1 < _input.Length)
            {
                string twoCharOp = _input.Substring(_position, 2);
                if (twoCharOp == "==" || twoCharOp == "++" || twoCharOp == "--" || twoCharOp == "+=" || twoCharOp == "-=")
                {
                    _position += 2;
                    return twoCharOp;
                }
            }
            _position++;
            return _input.Substring(start, 1);
        }
    }

}
