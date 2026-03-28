# Basic huffman encoding with CLI interface.

## Example usage: 
```
hf h - help
hf e input.txt output.hf - encodes normal text to compressed binary
hf d input.hf output.txt - decodes compressed binary to text file
hd d input.hf - print decoded content
cat input.hf | hf d - same as above
cat input.txt | hf e output.hf - encodes piped stdin to a file
```

Ecodes and decodes with basic huffman algorithm, serializes it to a file basically bit by bit. 
As a result needs to store byte padding in the header.

Also stores the frequency table in the headers. Storing the tree is inneficient, and reconstructing it is done in negligeble time. 
 
The header is for sure optimasable, but this is for education purposes.

*.hf file format:*
```
0x1a1a1a1a
(int32) padding
0x1a1a1a1a
(int32) unique_chars
0x1a1a1a1a
(char)c 0x00 (int32) frequency
(char)c 0x00 (int32) frequency
...
(char)c 0x00 (int32) frequency
0x00
(bytes) data....
```
