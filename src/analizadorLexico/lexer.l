%{
#include <stdio.h>
#include <string.h>
#include <stdlib.h>

int line_num = 1;
extern FILE *yyin;
%}

DIGIT   [0-9]
ID      [A-Za-z_][A-Za-z0-9_]*
NUM     {DIGIT}+(\.{DIGIT}+)?
STR     \"([^\\\"]|\\.)*\"

%%

[ \t]+                 ;
\n                     { line_num++; }
"/*"([^*]|\*+[^*/])*\*+"/"   ;
"//".*                 ;

{STR}                  { printf("{\"type\":\"STRING\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }
{NUM}                  { printf("{\"type\":\"NUMBER\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }
{ID}                   { printf("{\"type\":\"ID\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }
"=="|">="|"<="|"!="    { printf("{\"type\":\"OP\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }
[+\-*/=<>;:,(){}\[\]]  { printf("{\"type\":\"SYMBOL\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }
.                      { printf("{\"type\":\"ERROR\",\"lexeme\":\"%s\",\"line\":%d}\n", yytext, line_num); }

%%

int main(int argc, char **argv) {
    if (argc > 1) {
        yyin = fopen(argv[1], "r");
        if (!yyin) { perror("fopen"); return 1; }
    } else {
        yyin = stdin;
    }
    yylex();
    if (yyin && yyin != stdin) fclose(yyin);
    return 0;
}
int yywrap(void) { return 1; }