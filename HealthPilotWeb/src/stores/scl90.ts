import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { SCL90TestData, SCL90Question, SCL90Factor, SCL90Result, SCL90TestListItem, SCL90SubmitResult } from '@/types/scl90'
import { submitScl90Api, getScl90TestListApi } from '@/api/scl90'

// SCL-90 question items (English)
export const SCL90_QUESTIONS = [
  'Headaches',
  'Nervousness or shakiness inside',
  'Unwanted thoughts or ideas that won\'t leave your mind',
  'Faintness or dizziness',
  'Loss of sexual interest or pleasure',
  'Feeling critical of others',
  'The idea that someone else can control your thoughts',
  'Feeling that people are to blame for most of your troubles',
  'Trouble remembering things',
  'Worrying about sloppiness or carelessness',
  'Feeling easily annoyed or irritated',
  'Pains in chest or heart',
  'Feeling afraid in open spaces or on the street',
  'Feeling low in energy or slowed down',
  'Thoughts of ending your life',
  'Hearing voices that other people do not hear',
  'Trembling',
  'Feeling that most people cannot be trusted',
  'Poor appetite',
  'Crying easily',
  'Feeling shy or uneasy with the opposite sex',
  'Feeling that you are caught or trapped',
  'Suddenly scared for no reason',
  'Temper outbursts that you could not control',
  'Feeling afraid to go out of your house alone',
  'Blaming yourself for things',
  'Pains in lower back',
  'Feeling blocked in getting things done',
  'Feeling lonely',
  'Feeling blue',
  'Worrying or stewing about things',
  'Feeling no interest in things',
  'Feeling fearful',
  'Your feelings being easily hurt',
  'Other people being aware of your private thoughts',
  'Feeling that people will not give you credit for your achievements',
  'Feeling that people are unfriendly or dislike you',
  'Having to do things very slowly to ensure correctness',
  'Heart pounding or racing',
  'Nausea or upset stomach',
  'Feeling inferior to others',
  'Soreness of your muscles',
  'Feeling that people are watching you or talking about you',
  'Trouble falling asleep',
  'Having to check and double-check what you do',
  'Difficulty making decisions',
  'Feeling afraid to travel on buses, subways, or trains',
  'Trouble getting your breath',
  'Hot or cold spells',
  'Having to avoid certain things, places, or activities because they frighten you',
  'Your mind going blank',
  'Numbness or tingling in parts of your body',
  'A lump in your throat',
  'Feeling hopeless about the future',
  'Trouble concentrating',
  'Feeling weak in parts of your body',
  'Feeling tense or keyed up',
  'Heaviness in your arms or legs',
  'Thoughts of death or dying',
  'Eating too much',
  'Feeling self-conscious with others',
  'Having ideas or thoughts that are not your own',
  'Having urges to beat, injure, or harm someone',
  'Waking up early in the morning',
  'Having to repeat the same actions (e.g., washing hands, counting)',
  'Sleep that is restless or disturbed',
  'Having urges to break or smash things',
  'Having ideas that others do not share',
  'Feeling nervous when you are with people',
  'Feeling uneasy in crowds (e.g., shopping, at the movies)',
  'Feeling that things are not real',
  'Spells of terror or panic',
  'Feeling uncomfortable when you eat in public',
  'Getting into frequent arguments',
  'Feeling nervous when you are left alone',
  'Others not giving you proper credit for your achievements',
  'Feeling lonely even when you are with people',
  'Feeling so restless you could not sit still',
  'Feeling worthless',
  'Feeling that familiar things are strange or unreal',
  'Shouting or throwing things',
  'Feeling afraid you will faint in public',
  'Feeling that people will take advantage of you',
  'Having thoughts about sex that bother you a lot',
  'Feeling that you should be punished for your sins',
  'Feeling that you have to go too fast',
  'Feeling that something serious is wrong with your body',
  'Never feeling close to another person',
  'Feeling guilty',
  'Feeling that something is wrong with your mind',
]

// SCL-90 factor groupings
export const SCL90_FACTORS: Array<{
  name: string
  quesIndexArr: number[]
  result: Array<{
    point: number
    result: string
    intro: string
  }>
}> = [
  {
    name: 'Somatization',
    quesIndexArr: [0, 3, 11, 26, 39, 41, 47, 48, 51, 52, 55, 57],
    result: [
      {
        point: 1.85,
        result: `[Description]<br /><span class="tiTwo">The somatization dimension mainly reflects subjective physical discomfort, including cardiovascular, gastrointestinal, respiratory and other systemic discomfort, as well as headache, back pain, muscle aches, and other somatic manifestations of anxiety. The test indicates the subject feels physically well. The subject is relatively good at managing stress and therefore rarely shows psychosomatic symptoms. The subject feels healthy; perhaps because they cope with stress well, they do not feel excessive pressure in daily life.</span> <br /><br />[Guidance]<br /><span class="tiTwo">It is recommended that the subject regularly check their stress level and address accumulated tension and anxiety in time to prevent somatization (e.g. various physical discomforts). Maintain a positive, optimistic attitude and healthy habits such as balanced nutrition and regular exercise, and do not neglect routine medical check-ups to sustain physical and mental health.</span> `,
        intro: 'Subject feels physically well.',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The somatization dimension mainly reflects subjective physical discomfort, including cardiovascular, gastrointestinal, respiratory and other systemic discomfort, as well as headache, back pain, muscle aches, and other somatic manifestations of anxiety. The test indicates the subject currently has some physical discomfort. They may feel tense or anxious in daily life and have not attended to their psychological state in time, leading to some physical symptoms.</span><br /><br /> [Guidance]<br /><span class="tiTwo">If you often feel physical discomfort, try to clarify whether it is due to physical or psychological factors—a full medical check-up can help. If no organic disease is found, the discomfort may be subjective and related to distress or excessive stress. For mild symptoms, increase physical exercise and, with professional guidance, learn simple relaxation and self-regulation to prevent worsening. For more severe symptoms, consider systematic psychological counseling or treatment.</span>`,
        intro: 'Subject reports some physical discomfort.',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The somatization dimension mainly reflects subjective physical discomfort, including cardiovascular, gastrointestinal, respiratory and other systemic discomfort, as well as headache, back pain, muscle aches, and other somatic manifestations of anxiety. The test indicates the subject currently has notable physical discomfort, possibly in cardiovascular, gastrointestinal, respiratory or other systems, or as headache, back pain, muscle aches or fatigue. The subject feels high stress in life, and accumulated tension and anxiety have led to somatization and various physical complaints.</span> <br /><br />[Guidance]<br /><span class="tiTwo">If you often feel physical discomfort, clarify whether it is physical or psychological in origin—a full medical check-up can help. If no organic disease is found, the discomfort may be subjective and related to distress or excessive stress. For mild symptoms, increase exercise and learn simple relaxation and self-regulation with professional guidance. For more severe symptoms, consider systematic psychological counseling or treatment.</span>`,
        intro: 'Subject reports significant physical discomfort.',
      },
    ],
  },
  {
    name: 'Obsessive-Compulsive',
    quesIndexArr: [2, 8, 9, 27, 37, 44, 45, 50, 54, 64],
    result: [
      {
        point: 2.2,
        result: `[Description]<br /><span class="tiTwo">The obsessive-compulsive dimension refers mainly to unnecessary thoughts, impulses or behaviors that one cannot shake off, and to common perceptual difficulties (e.g. "mind going blank", "poor memory"). The test indicates no tendency toward rigidity, excessive doubt or perfectionism. The subject can face life's gains and losses with a calm attitude and maintain a healthy mindset. The subject has little or no obsessive thinking or behavior in daily life.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject is advised to maintain the current state: face life with a calm attitude, accept gains and losses with equanimity, avoid setting overly high standards for self and others, and keep a moderate level of stress to sustain a healthy mindset.</span>`,
        intro: 'No obsessive-compulsive symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The obsessive-compulsive dimension refers mainly to unnecessary thoughts, impulses or behaviors that one cannot shake off, and to common perceptual difficulties (e.g. "mind going blank", "poor memory"). The test indicates the subject may sometimes be troubled by demanding detail and perfection in behavior and thinking. Under stress they may not adjust in time and may set high standards for self and others, causing distress in life.</span><br /><br />[Guidance]<br /><span class="tiTwo">If you tend to be overly critical or perfectionistic, learning basic mental health knowledge can help. Under such guidance, make some adjustments to prevent the problem from worsening; if it feels serious, seek help from a counselor. Avoid excessive self-control and self-focus; do not over-doubt or chase detail and perfection, or you may remain tense and anxious. If self-help is not enough, seek professional psychological help.</span>`,
        intro: 'Mild obsessive-compulsive symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The obsessive-compulsive dimension refers mainly to unnecessary thoughts, impulses or behaviors that one cannot shake off, and to common perceptual difficulties (e.g. "mind going blank", "poor memory"). The test indicates the subject is overly focused on detail and perfection, overthinks many things, and has considerable behavioral and mental distress. There may be a perfectionistic tendency, with high demands on self and others, causing significant difficulty for both.</span><br /><br />[Guidance]<br /><span class="tiTwo">If you tend to be overly critical or perfectionistic, learning basic mental health knowledge can help. Under such guidance, make adjustments to prevent worsening; if it feels serious, seek help from a counselor. Avoid excessive self-control and self-focus; do not over-doubt or chase detail and perfection. If self-help is not enough, seek professional psychological help.</span>`,
        intro: 'Obsessive-compulsive symptoms present',
      },
    ],
  },
  {
    name: 'Interpersonal Sensitivity',
    quesIndexArr: [5, 20, 33, 35, 36, 40, 60, 68, 72],
    result: [
      {
        point: 2.16,
        result: `[Description]<br /><span class="tiTwo">The interpersonal sensitivity dimension mainly reflects feelings of unease and inferiority, especially when comparing oneself to others. High scorers often have marked inferiority, dejection, or poor relationships; self-consciousness and negative expectations in social situations also contribute. The test indicates the subject can communicate freely and get along well with others and has good relationships. The subject does not show interpersonal sensitivity problems.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject is advised to maintain the current state: stay optimistic, confident and open in relationships and broaden or deepen contact with others. Building stable, deeper relationships gives a sense of value and belonging and makes self-acceptance easier; when one accepts oneself, being accepted by others becomes easier, forming a positive cycle.</span>`,
        intro: 'No interpersonal sensitivity symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The interpersonal sensitivity dimension mainly reflects feelings of unease and inferiority, especially when comparing oneself to others. The test indicates the subject's social circle is often narrow, with a limited number of friends, and they have not yet developed good interpersonal skills.</span><br /><br />[Guidance]<br /><span class="tiTwo">For milder cases, try to learn interpersonal skills and improve the quality of friendships; for more severe cases, try to step out of your inner world and make more friends. Seek help from a professional counselor when needed.</span>`,
        intro: 'Mild interpersonal sensitivity symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The interpersonal sensitivity dimension mainly reflects feelings of unease and inferiority, especially when comparing oneself to others. The test indicates the subject needs to improve in social interaction: they often do not initiate contact with others, lack close friends, and find it hard to gain others' recognition.</span><br /><br />[Guidance]<br /><span class="tiTwo">For milder cases, try to learn interpersonal skills and improve the quality of friendships; for more severe cases, try to step out of your inner world and make more friends. Seek help from a professional counselor when needed.</span>`,
        intro: 'Interpersonal sensitivity symptoms present',
      },
    ],
  },
  {
    name: 'Depression',
    quesIndexArr: [4, 13, 14, 19, 21, 25, 28, 29, 30, 31, 53, 70, 78],
    result: [
      {
        point: 2.09,
        result: `[Description]<br /><span class="tiTwo">The depression dimension reflects depressed, distressed feelings and mood, with reduced interest in life, lack of motivation, and loss of energy, as well as disappointment, pessimism, and other cognitive and somatic features of depression. The test indicates the subject has no depressive symptoms. The subject is positive and optimistic and can maintain a cheerful mindset in daily life.</span><br /><br />[Guidance]<br /><span class="tiTwo">It is hoped the subject can continue to maintain a cheerful mindset. Setbacks and worries are inevitable; even healthy people may sometimes feel temporarily low or discouraged. Recognizing these feelings and regulating them appropriately, and choosing suitable coping strategies, can help one move out of low mood and face life's challenges positively.</span>`,
        intro: 'No depressive symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The depression dimension reflects depressed, distressed feelings and mood, with reduced interest in life, lack of motivation, and loss of energy. The test indicates the subject occasionally feels down or depressed.</span><br /><br />[Guidance]<br /><span class="tiTwo">When facing setbacks and worries, temporary low mood is normal. Recognizing these feelings and regulating them appropriately, and choosing suitable coping methods, can help one recover and face life positively. When feeling low, try to talk and vent; if possible, learn some basic mental health knowledge. Under such guidance, develop more positive ways of thinking; give yourself time to relax and talk, do things that bring you joy, and set goals to enrich your life. If symptoms are more severe, consider systematic psychological counseling or treatment as soon as possible.</span>`,
        intro: 'Mild depressive symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The depression dimension reflects depressed, distressed feelings and mood, with reduced interest in life, lack of motivation, and loss of energy. The test indicates the subject's depressive symptoms are relatively severe. The subject often feels depressed, has little interest in anything, is unwilling to be active, lacks confidence in life, and feels pessimistic or hopeless.</span><br /><br />[Guidance]<br /><span class="tiTwo">When feeling low, try to talk and vent; if possible, learn some basic mental health knowledge. Under such guidance, develop more positive ways of thinking; give yourself time to relax and talk, do things that bring you joy, and set goals to enrich your life. If symptoms are more severe, consider systematic psychological counseling or treatment as soon as possible.</span>`,
        intro: 'Depressive symptoms present',
      },
    ],
  },
  {
    name: 'Anxiety',
    quesIndexArr: [1, 16, 22, 32, 38, 56, 71, 77, 79, 85],
    result: [
      {
        point: 1.82,
        result: `[Description]<br /><span class="tiTwo">The anxiety dimension includes symptoms and experiences clearly related to clinical anxiety, such as restlessness, nervousness, tension, and somatic reactions (e.g. trembling). The test indicates the subject has no anxiety symptoms. Stress in daily life is not high, or they manage it in a relatively appropriate way; it is recommended to keep stress at a manageable level.</span><br /><br />[Guidance]<br /><span class="tiTwo">When facing crisis or setbacks, most people experience some anxiety; moderate anxiety can mobilize coping and is healthy. Only prolonged, excessive anxiety that affects life and work and does not help solve problems needs to be addressed. Even with current anxiety at a moderate level, it is useful to learn methods to manage and reduce anxiety (e.g. muscle relaxation, deep breathing) for sudden stress and to maintain mental health.</span>`,
        intro: 'No anxiety symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The anxiety dimension includes symptoms and experiences clearly related to clinical anxiety, such as restlessness, nervousness, tension, and somatic reactions (e.g. trembling). The test indicates the subject occasionally has anxiety or restlessness.</span><br /><br />[Guidance]<br /><span class="tiTwo">Under stress, some anxiety is normal; moderate anxiety can help one cope and is healthy. Only prolonged, excessive anxiety that affects life and work needs to be addressed. If you often feel anxious, learn simple relaxation methods under professional guidance and practice venting and relaxation to prevent worsening. You can also talk to a counselor. If self-help is not enough, consider systematic psychological counseling or treatment.</span>`,
        intro: 'Mild anxiety symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The anxiety dimension includes symptoms and experiences clearly related to clinical anxiety, such as restlessness, nervousness, tension, and somatic reactions (e.g. trembling). The test indicates the subject's anxiety symptoms are relatively severe.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject has felt excessively anxious for a prolonged period, affecting normal life and work. Learn simple relaxation methods under professional guidance and practice venting and relaxation to prevent worsening. You can also talk to a counselor. If self-help is not enough, consider systematic psychological counseling or treatment as soon as possible.</span>`,
        intro: 'Anxiety symptoms present',
      },
    ],
  },
  {
    name: 'Hostility',
    quesIndexArr: [10, 23, 62, 66, 73, 80],
    result: [
      {
        point: 2.04,
        result: `[Description]<br /><span class="tiTwo">The hostility dimension reflects the subject's hostile attitudes in thought, feeling, and behavior, from irritability and arguing to throwing things, fighting, and uncontrollable outbursts. The test indicates the subject has a good mindset, is tolerant and understanding in many situations, and is relatively emotionally stable. A friendly, open attitude earns trust, understanding, and support.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject does not show hostility. A friendly, open attitude helps build friendships and gain trust, understanding, and support. Maintaining this open, optimistic outlook can keep life harmonious and fulfilling.</span>`,
        intro: 'No hostility symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The hostility dimension reflects the subject's hostile attitudes in thought, feeling, and behavior. The test indicates the subject is sometimes emotionally unstable and lacks control.</span><br /><br />[Guidance]<br /><span class="tiTwo">If you hold on to certain issues and get angry easily, try to regulate and control your emotions: remind yourself to stay calm when angry, relax before losing your temper (e.g. deep breathing), and use appropriate ways to vent and calm down. Practice self-regulation, think about others' strengths and good points, and remind yourself to be more tolerant and accepting. If self-help is not enough, seek help from a professional counselor.</span>`,
        intro: 'Mild hostility symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The hostility dimension reflects the subject's hostile attitudes in thought, feeling, and behavior. The test indicates the subject behaves impulsively and is often emotionally unstable with poor control.</span><br /><br />[Guidance]<br /><span class="tiTwo">If you tend to be narrow-minded, unfriendly, or lacking in tolerance, and have few friends, try to regulate your emotions: stay calm when angry, relax before losing your temper (e.g. deep breathing), and use appropriate venting and self-regulation. Practice thinking about others' strengths and being more tolerant and accepting. If self-help is not enough, seek help from a professional counselor.</span>`,
        intro: 'Hostility symptoms present',
      },
    ],
  },
  {
    name: 'Phobic Anxiety',
    quesIndexArr: [12, 24, 46, 49, 69, 74, 81],
    result: [
      {
        point: 1.66,
        result: `[Description]<br /><span class="tiTwo">The phobic anxiety dimension reflects symptoms similar to traditional phobic states or agoraphobia: fear of travel, open spaces, crowds, public places, or transport, as well as social phobia (fear of interacting with others). The test indicates the subject has no phobic symptoms.</span><br /><br />[Guidance]<br /><span class="tiTwo">Feeling fear in genuinely frightening situations is normal. Many people occasionally fear certain ordinary situations (e.g. heights, water). As long as the degree is not severe and does not affect daily life, there is no need for concern.</span>`,
        intro: 'No phobic symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The phobic anxiety dimension reflects symptoms similar to traditional phobic states or agoraphobia. The test indicates the subject has some inner phobic tendency; to some extent they fear more things than is typical.</span><br /><br />[Guidance]<br /><span class="tiTwo">Direct attention and energy toward meaningful, achievable goals; focus on action. Take part in group activities to reduce tension, build resilience, and develop a more open character. Improve your ability to handle life events, practice understanding and tolerance toward others, and regulate your emotions and impulses. If you cannot overcome the fear on your own, seek counseling as soon as possible.</span>`,
        intro: 'Mild phobic symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">The phobic anxiety dimension reflects symptoms similar to traditional phobic states or agoraphobia. The test indicates the subject shows phobic-like feelings or behavior to some degree, with strong inner insecurity and a sense that the environment is unsafe and full of threat.</span><br /><br />[Guidance]<br /><span class="tiTwo">Direct attention and energy toward meaningful, achievable goals; focus on action. Take part in group activities to reduce tension, build resilience, and develop a more open character. Improve your ability to handle life events, practice understanding and tolerance toward others, and regulate your emotions and impulses. If you cannot overcome the fear on your own, seek counseling as soon as possible.</span>`,
        intro: 'Phobic symptoms present',
      },
    ],
  },
  {
    name: 'Paranoid Ideation',
    quesIndexArr: [7, 17, 42, 67, 75, 82],
    result: [
      {
        point: 2,
        result: `[Description]<br /><span class="tiTwo">Paranoid ideation is a complex concept; this dimension refers mainly to thinking patterns such as projective thinking, hostility, suspicion, ideas of reference, delusions, passivity experiences, and grandiosity. The test indicates no paranoid tendency in the subject's personality. The subject can view people and events around them in an objective, rational way without being overly demanding or extreme.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject does not show paranoid symptoms. It is recommended to maintain this attitude: keep trust in oneself and the world, exchange views with others regularly, recognize that different viewpoints exist, and correct overly rigid views so as to see the world more objectively and reasonably.</span>`,
        intro: 'No paranoid symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">Paranoid ideation refers mainly to thinking patterns such as projective thinking, hostility, suspicion, ideas of reference, delusions, passivity experiences, and grandiosity. The test indicates the subject may sometimes be stubborn or suspicious and hold extreme views, finding it hard to see the world objectively and reasonably.</span><br /><br />[Guidance]<br /><span class="tiTwo">Try not to be overly sensitive or suspicious; avoid staying in a constant state of vigilance and tension. Under professional guidance, adjust mildly paranoid thinking to prevent worsening. Be more tolerant, try to see the positive side, and work on trusting others and accepting people and situations. If self-help is not enough, seek help from a counselor.</span>`,
        intro: 'Mild paranoid symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">Paranoid ideation refers mainly to thinking patterns such as projective thinking, hostility, suspicion, ideas of reference, delusions, passivity experiences, and grandiosity. The test indicates a stubborn, suspicious tendency in the subject. They have difficulty viewing people and events objectively and rationally, tend to be demanding and extreme, hold many rigid views, and find it hard to accept others' opinions.</span><br /><br />[Guidance]<br /><span class="tiTwo">Try not to be overly sensitive or suspicious; avoid staying in a constant state of vigilance and tension. Under professional guidance, adjust paranoid thinking to prevent worsening. Be more tolerant, try to see the positive side, and work on trusting others and accepting people and situations. If self-help is not enough, seek help from a counselor.</span>`,
        intro: 'Paranoid symptoms present',
      },
    ],
  },
  {
    name: 'Psychoticism',
    quesIndexArr: [6, 15, 34, 61, 76, 83, 84, 86, 87, 89],
    result: [
      {
        point: 1.71,
        result: `[Description]<br /><span class="tiTwo">The psychoticism dimension mainly reflects symptoms such as auditory hallucinations, thought broadcasting, feelings of being controlled, and other non-first-rank psychotic features (e.g. schizophrenia-related items). The test indicates no psychotic tendency. The subject can face life and work with stable mood and rational thinking, which reflects mental health.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject does not show psychotic symptoms. Continue to maintain these attitudes and behaviors to sustain mental health.</span>`,
        intro: 'No psychotic symptoms',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">The psychoticism dimension mainly reflects symptoms such as auditory hallucinations, thought broadcasting, feelings of being controlled, and other non-first-rank psychotic features. The test indicates some manifestations that may need attention. The subject may have encountered life events that are hard to accept and may not have adjusted in time, leading to some unusual manifestations.</span><br /><br />[Guidance]<br /><span class="tiTwo">If psychotic-like tendencies appear, seek counseling as soon as possible. Referral to a mental health service for treatment may be necessary.</span>`,
        intro: 'Mild psychotic symptoms',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">Suspicious symptoms are present. The subject may have suffered major traumatic events and psychological or physical setbacks leading to abnormal symptoms; this should be taken very seriously.</span><br /><br />[Guidance]<br /><span class="tiTwo">If psychotic-like tendencies appear, seek counseling as soon as possible. Referral to a mental health service for treatment may be necessary.</span>`,
        intro: 'Psychotic symptoms present',
      },
    ],
  },
  {
    name: 'Other',
    quesIndexArr: [18, 43, 58, 59, 63, 65, 88],
    result: [
      {
        point: 2,
        result: `[Description]<br /><span class="tiTwo">This dimension mainly reflects sleep, diet, and feelings of guilt. The test indicates the subject's psychological state in these areas is at a healthy level.</span><br /><br />[Guidance]<br /><span class="tiTwo">The subject shows no abnormality in sleep, diet, or guilt. It is recommended to maintain good sleep and dietary habits and to take part in activities and mental health programs offered by counseling services when available.</span>`,
        intro: 'Good sleep and dietary habits',
      },
      {
        point: 3.5,
        result: `[Description]<br /><span class="tiTwo">This dimension mainly reflects sleep, diet, and feelings of guilt. The test indicates the subject's psychological state in these areas is relatively healthy.</span><br /><br />[Guidance]<br /><span class="tiTwo">Pay attention to adequate sleep and rest and develop good eating habits. If you have problems with insomnia or guilt, contact a counselor for support.</span>`,
        intro: 'Normal sleep and dietary habits',
      },
      {
        point: 5,
        result: `[Description]<br /><span class="tiTwo">This dimension mainly reflects sleep, diet, and feelings of guilt. The test indicates the subject has some psychological difficulty in sleep, diet, or guilt that deserves attention.</span><br /><br />[Guidance]<br /><span class="tiTwo">Balance work and rest and ensure adequate sleep and rest; chronic sleep deprivation easily leads to fatigue and poor concentration, and sleep is closely related to healthy work and study. Pay attention to diet and develop good eating habits. If you have problems with insomnia or guilt, contact a counselor in time for support.</span>`,
        intro: 'Poor sleep and dietary habits',
      },
    ],
  },
]

export const useSCL90Store = defineStore('scl90', () => {
  /** Test history list (from GetTestList API) */
  const testHistory = ref<SCL90TestListItem[]>([])
  /** List loading state */
  const listLoading = ref(false)

  // Initialize question array (generated locally, content in frontend)
  const initQuestions = (): SCL90Question[] => {
    return SCL90_QUESTIONS.map((question, index) => ({
      index,
      question,
      point: null,
    }))
  }

  // src/stores/scl90.ts — SCL-90 Scoring Algorithm
  // Calculate assessment result
  const calculateResult = (questionArr: SCL90Question[]) => {
    // Step 1: Compute global total and average
    let totalPoint = 0
    questionArr.forEach((item) => {
      if (item.point) {
        totalPoint += item.point
      }
    })

    // Average score
    const averageScore = (totalPoint / 90).toFixed(2)

    // Step 2: Score each of the 10 psychological factors
    const groupedQues: SCL90Factor[] = SCL90_FACTORS.map((factor) => {
      let total = 0
      factor.quesIndexArr.forEach((index) => {
        if (questionArr[index].point) {
          total += questionArr[index].point!
        }
      })

      const averageScore = (total / factor.quesIndexArr.length).toFixed(2)
      const avgScore = parseFloat(averageScore)

      // Step 3: Determine severity band (0=Normal, 1=Mild, 2=Severe)
      let resultIndex = 0
      if (avgScore <= factor.result[0].point) {
        resultIndex = 0
      } else if (avgScore > factor.result[0].point && avgScore < factor.result[1].point) {
        resultIndex = 1
      } else {
        resultIndex = 2
      }

      const selectedResult = factor.result[resultIndex]

      return {
        name: factor.name,
        quesIndexArr: factor.quesIndexArr,
        total,
        averageScore: avgScore,
        analysis: selectedResult.result,
        state: resultIndex as 0 | 1 | 2,
        intro: selectedResult.intro,
        result: factor.result,
      }
    })

    // Overall analysis text
    const sumList = [
      `Mental health level is good. The subject rarely has psychosomatic discomfort (e.g. breathlessness, palpitations, pain, fatigue) or unnecessary obsessive thoughts/behaviors; overall can face life with a positive mindset, handle setbacks and stress, adapt to social life, and gain satisfaction and a sense of worth. Keep a calm, optimistic attitude and maintain mental health balance.`,
      `Mental health needs attention. The subject may have physical symptoms, anxiety, low mood, low self-esteem, withdrawal, or other difficulties that affect daily life. Focus on mental health: cultivate an optimistic outlook and self-confidence, learn stress management and social skills, build a support network, and use self-regulation or professional help when needed.`,
    ]

    const avgList = [
      `[Description]<br />The subject's mental health level is good; they can face life with a relatively positive mindset, handle setbacks and stress fairly well, adapt to social life, and gain some satisfaction from work and life. <br /><br /> [Guidance]<br />Continue to maintain a calm, optimistic, and cheerful attitude. Pay attention to maintaining mental health balance.`,
      `[Description]<br />The subject's mental health condition needs attention. One or more factors may exceed the normal adult norm and may affect daily life and work. <br /><br /> [Guidance]<br />Stay proactive, maintain social competence, build a supportive social network, and learn mental health and self-regulation skills. If self-help is insufficient, consider professional psychological help.`,
    ]

    // Step 4: Derive overall psychological health interpretation
    const psyResult: SCL90Result = {
      totalPoint,
      averageScore,
      analysis: totalPoint < 160 ? sumList[0] : sumList[1],
      avgAnalysis: parseFloat(averageScore) < 1.87 ? avgList[0] : avgList[1],
    }

    return {
      questionArr,
      groupedQues,
      psyResult,
    }
  }

  /**
   * Submit assessment (calls backend API, no local write)
   * @returns This assessment id, for navigating to result page
   */
  const submitTestResult = async (testData: Omit<SCL90TestData, 'id' | 'createdAt'>): Promise<SCL90SubmitResult> => {
    const res = await submitScl90Api({
      questionArr: testData.questionArr,
      groupedQues: testData.groupedQues,
      psyResult: testData.psyResult,
    })
    if (!res.data) throw new Error('Submission failed')
    return res.data
  }

  /** Load test history list (calls backend GetTestList) */
  const loadTestList = async () => {
    listLoading.value = true
    try {
      const res = await getScl90TestListApi({ page: 1, pageSize: 50 })
      testHistory.value = res.data ?? []
    } finally {
      listLoading.value = false
    }
  }

  /** Get test history list (currently loaded list) */
  const getTestHistory = () => {
    return testHistory.value
  }

  return {
    testHistory,
    listLoading,
    initQuestions,
    calculateResult,
    submitTestResult,
    loadTestList,
    getTestHistory,
  }
})

