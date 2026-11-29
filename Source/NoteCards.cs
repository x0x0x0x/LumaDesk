using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
namespace LumaDesk {
public class NoteLine {public int Index;public string Text;public bool Task,Done;}
public class NoteCard {public Note Note;public Rectangle Bounds;public List<NoteLine> Lines;public bool Checklist;}
public static class NoteCards {
 // Keep a local presentation order; UpdatedUtc still participates in synchronization.
 public static void EnsureOrder(State state){var notes=state.Notes??new List<Note>();var ids=new HashSet<string>(notes.Select(n=>n.Id),StringComparer.Ordinal);var previous=(state.NoteOrder??new List<string>()).Where(id=>id!=null&&ids.Contains(id)).Distinct(StringComparer.Ordinal).ToList();var known=new HashSet<string>(previous,StringComparer.Ordinal);var added=NotesModel.Order(notes.Where(n=>!known.Contains(n.Id))).Select(n=>n.Id);state.NoteOrder=added.Concat(previous).ToList();}
 public static List<Note> Order(State state){EnsureOrder(state);var map=state.Notes.ToDictionary(n=>n.Id,StringComparer.Ordinal);return state.NoteOrder.Select(id=>map[id]).ToList();}
 public const int Top=58,Bottom=266,Gap=6;
 static readonly Regex TaskPattern=new Regex(@"^(\s*(?:-\s+)?\[)([ xX])(\]\s*)(.*)$");
 public static List<NoteLine> Lines(string body){var result=new List<NoteLine>();var lines=(body??"").Replace("\r\n","\n").Split(new[]{'\n'});for(int i=0;i<lines.Length;i++){var m=TaskPattern.Match(lines[i]);result.Add(new NoteLine{Index=i,Text=m.Success?m.Groups[4].Value:lines[i],Task=m.Success,Done=m.Success&&m.Groups[2].Value!=" "});}return result;}
 public static int Height(Note n){return 36;}
 public static int MaxScroll(State s){return Math.Max(0,Order(s).Count*(36+Gap)-Gap-(Bottom-Top));}
 public static List<NoteCard> Layout(State s,int scroll){var ordered=Order(s);int max=Math.Max(0,ordered.Count*(36+Gap)-Gap-(Bottom-Top)),y=Top-Math.Max(0,Math.Min(max,scroll));var cards=new List<NoteCard>();foreach(var n in ordered){cards.Add(new NoteCard{Note=n,Bounds=new Rectangle(18,y,324,36),Lines=new List<NoteLine>(),Checklist=false});y+=36+Gap;}return cards;}
 public static int ColorIndex(Note n){uint h=2166136261;foreach(char c in n.Id??"")h=unchecked((h^c)*16777619);return (int)(h%4);}
 public static Note Toggle(Note original,int lineIndex){var copy=CloudJson.Copy(original);var lines=(copy.Body??"").Replace("\r\n","\n").Split(new[]{'\n'});if(lineIndex<0||lineIndex>=lines.Length)return copy;var m=TaskPattern.Match(lines[lineIndex]);if(!m.Success)return copy;lines[lineIndex]=m.Groups[1].Value+(m.Groups[2].Value==" "?"x":" ")+m.Groups[3].Value+m.Groups[4].Value;copy.Body=string.Join(original.Body.Contains("\r\n")?"\r\n":"\n",lines);copy.UpdatedUtc=DateTime.UtcNow.ToString("o",System.Globalization.CultureInfo.InvariantCulture);return copy;}
 public static bool TaskAt(NoteCard card,Point point,out int index){index=-1;if(!card.Checklist||point.X<card.Bounds.X+12||point.X>card.Bounds.X+34)return false;int row=(point.Y-card.Bounds.Y-42)/24;if(point.Y<card.Bounds.Y+42||row<0||row>=card.Lines.Count||!card.Lines[row].Task)return false;index=card.Lines[row].Index;return true;}
}
}
